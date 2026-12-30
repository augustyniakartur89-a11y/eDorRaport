using System.Globalization;
using System.Xml.Linq;
using eDorReport.Models;

namespace eDorReport.Services;

public class XmlParserService
{
    private static XElement? Node(XContainer root, string name) => root.Descendants()
        .FirstOrDefault(x => x.Name.LocalName.Equals(name, StringComparison.OrdinalIgnoreCase));

    private static string Value(XContainer root, string name) => Node(root, name)?.Value.Trim() ?? "";

    private static string Attribute(XElement element, string name) => element.Attributes()
        .FirstOrDefault(x => x.Name.LocalName.Equals(name, StringComparison.OrdinalIgnoreCase))?.Value ?? "";

    private static string Identity(XDocument document, string section)
    {
        var parent = Node(document, section);
        if (parent == null) return "";
        var attributes = parent.Descendants().Where(x => x.Name.LocalName == "Attribute").ToList();
        string A(string name) => attributes.FirstOrDefault(x => Attribute(x, "FriendlyName") == name)?.Value.Trim() ?? "";
        if (A("LegalName") is { Length: > 0 } legal) return legal;
        var personal = string.Join(" ", new[] { A("FirstName"), A("FamilyName") }.Where(x => x != ""));
        if (personal != "") return personal;
        var company = Value(parent, "NazwaPodmiotu");
        if (company != "") return company;
        return string.Join(" ", new[] { Value(parent, "Imie"), Value(parent, "Nazwisko") }.Where(x => x != ""));
    }

    private static string SignatureMetadata(XDocument doc, string name)
    {
        var node = doc.Descendants().FirstOrDefault(x => x.Name.LocalName == "AtrybutPodpisu" && Attribute(x, "nazwaAtrybutu") == name);
        return node == null ? "" : Value(node, "WartoscAtrybutu");
    }

    private static DateTimeOffset? Date(string text) =>
        DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out var result) ? result : null;

    private static readonly Dictionary<string, string> Names = new(StringComparer.OrdinalIgnoreCase)
    {
        ["A1"]="Nadanie", ["A2"]="Odrzucenie nadania", ["B1"]="Akceptacja przekazania",
        ["B2"]="Odrzucenie przekazania", ["B3"]="Błąd przekazania",
        ["D1"]="Gotowe do odbioru", ["D2"]="Błąd przygotowania", ["D3"]="Powiadomienie adresata",
        ["D4"]="Błąd powiadomienia", ["E1"]="Odebranie", ["E2"]="Błąd dostarczenia",
        ["H.DW"]="Odrzucenie przesyłki po walidacji", ["BPOX"]="Potwierdzenie otrzymania", ["EPO"]="Karta EPO"
    };

    // Jeden BPOX zawiera kilka chwil procesowych, więc tworzymy odrębne punkty osi czasu.
    public List<DeliveryEvent> ParseAll(string xml, string fileName)
    {
        var doc = XDocument.Parse(xml, LoadOptions.None);
        if (doc.Root?.Name.LocalName == "KartaEpo")
            return new List<DeliveryEvent> { ParseEpo(doc, fileName) };
        var title = Value(doc, "TytulDokumentu");
        var isBpox = Node(doc, "TrescDokumentu") != null &&
            title.Equals("Potwierdzenie otrzymania", StringComparison.OrdinalIgnoreCase);
        if (!isBpox) return new List<DeliveryEvent> { Parse(xml, fileName) };
        var message = Value(doc, "IdentyfikatorWiadomosci");
        var sender = Identity(doc, "DaneNadawcy");
        var recipient = Identity(doc, "DaneAdresata");
        var authorized = Node(doc, "UzytkownikUpowazniony");
        var receiver = authorized == null ? "" : string.Join(" ", new[]
        {
            Value(authorized, "Imie"), Value(authorized, "Nazwisko")
        }.Where(x => !string.IsNullOrWhiteSpace(x)));
        var evidenceId = Value(doc, "IdentyfikatorDowoduPotwierdzenia");
        var signature = Node(doc, "Signature") != null ?
            "Wykryto element podpisu XML. Nie wykonano weryfikacji kryptograficznej." :
            "W próbce nie wykryto podpisu XML. Nie przesądza to o oryginalnym dokumencie.";
        var points = new (string Field, string Label)[]
        {
            ("DataNadaniaPrzesylki", "Nadanie przesyłki"),
            ("DataAkceptacjiNadaniaPrzesylki", "Akceptacja nadania"),
            ("DataUdostepnieniaDoOdbioru", "Udostępnienie do odbioru"),
            ("DataPrzekazaniaAdresatowi", "Przekazanie według dowodu BPOX")
        };
        var result = new List<DeliveryEvent>();
        foreach (var point in points)
        {
            var raw = Value(doc, point.Field);
            if (string.IsNullOrWhiteSpace(raw)) continue;
            result.Add(new DeliveryEvent
            {
                Code = "BPOX", Name = point.Label, EventId = evidenceId,
                MessageIdentifier = message, PurdeIdentifier = message, SenderName = sender, RecipientName = recipient,
                SourceFile = fileName, EventTime = Date(raw), SignatureInfo = signature,
                ReceivedBy = receiver, ReceiverRole = receiver == "" ? "" : "Użytkownik upoważniony wskazany w BPOX"
            });
        }
        if (result.Count == 0) return new List<DeliveryEvent> { Parse(xml, fileName) };
        return result;
    }

    // KartaEpo: odczyt metadanych, nie walidacja podpisu ani stwierdzenie skutku prawnego.
    private static DeliveryEvent ParseEpo(XDocument doc, string fileName)
    {
        var shipment = Node(doc, "Przesylka");
        var sender = shipment == null ? "" : Value(Node(shipment, "Nadawca") ?? shipment, "Nazwa");
        var recipientNode = shipment == null ? null : Node(shipment, "Adresat");
        var recipient = recipientNode == null ? "" : string.Join(" ", new[] {
            Value(recipientNode, "Nazwa"), Value(recipientNode, "Nazwa2")
        }.Where(x => !string.IsNullOrWhiteSpace(x)));
        var annotation = Node(doc, "AdnotacjaKoncowa");
        var operatorNode = annotation == null ? null : Node(annotation, "Operator");
        var operatorName = operatorNode == null ? "" : string.Join(" ", new[] {
            Value(operatorNode, "Imie"), Value(operatorNode, "Nazwisko")
        }.Where(x => !string.IsNullOrWhiteSpace(x)));
        var deliveryKind = annotation == null ? "" : Value(annotation, "RodzajDoreczenie");
        var deliverySubject = annotation == null ? "" : Value(annotation, "PodmiotDoreczenia");
        var annotationText = annotation == null ? "" : Value(annotation, "TrescAdnotacji");
        var rawImage = Value(doc, "PodpisObraz");
        var imageDataUrl = "";
        if (!string.IsNullOrWhiteSpace(rawImage) && rawImage.Length < 2_000_000)
        {
            try {
                var imageBytes = Convert.FromBase64String(rawImage);
                if (imageBytes.Length >= 8 && imageBytes.Length <= 1_000_000 &&
                    imageBytes[0] == 137 && imageBytes[1] == 80 && imageBytes[2] == 78 && imageBytes[3] == 71)
                    imageDataUrl = "data:image/png;base64," + rawImage;
            } catch (FormatException) { }
        }
        var signingImagePresent = imageDataUrl != "";
        var certificateSubject = Value(doc, "X509SubjectName");
        var certificateIssuer = Value(doc, "X509IssuerName");
        var signingTime = Value(doc, "SigningTime");
        var hasSignature = Node(doc, "Signature") != null && Node(doc, "SignatureValue") != null;
        var signatureInfo = hasSignature
            ? "Wykryto podpis XML (ds:Signature). "
            : "Nie wykryto podpisu XML. ";
        if (certificateSubject != "") signatureInfo += "Podmiot certyfikatu: " + certificateSubject + ". ";
        if (certificateIssuer != "") signatureInfo += "Wystawca certyfikatu: " + certificateIssuer + ". ";
        if (signingTime != "") signatureInfo += "Czas podpisania według XML: " + signingTime + ". ";
        signatureInfo += signingImagePresent
            ? "Wykryto obraz podpisu odręcznego w PodpisObraz. "
            : "Brak rozpoznanego obrazu podpisu odręcznego. ";
        if (deliveryKind != "") signatureInfo += "Rodzaj doręczenia według adnotacji: " + deliveryKind + ". ";
        if (deliverySubject != "") signatureInfo += "Podmiot doręczenia według adnotacji: " + deliverySubject + ". ";
        if (annotationText != "") signatureInfo += "Treść adnotacji: " + annotationText + ". ";
        signatureInfo += "Nie wykonano weryfikacji kryptograficznej, statusu certyfikatu ani znacznika czasu. Raport nie jest podpisanym dowodem.";
        return new DeliveryEvent {
            Code = "EPO", Name = deliveryKind.Equals("DORECZENIE", StringComparison.OrdinalIgnoreCase) ? "Doręczenie według Karty EPO" : "Adnotacja w Karcie EPO – sposób doręczenia do weryfikacji",
            EventId = Value(doc, "IdKartyEPO"),
            MessageIdentifier = shipment == null ? "" : Value(shipment, "IdPrzesylki"),
            ShipmentNumber = shipment == null ? "" : Value(shipment, "IdPrzesylki"),
            PuhTrackingNumber = shipment == null ? "" : Value(shipment, "NumerNadania"),
            SenderName = sender, RecipientName = recipient,
            EventTime = Date(annotation == null ? "" : Value(annotation, "DataZdarzenia")),
            ReceivedBy = deliveryKind.Equals("DORECZENIE", StringComparison.OrdinalIgnoreCase) ? annotationText : "",
            ReceiverRole = deliverySubject == "PELNOLETNI_DOMOWNIK" ? "Pełnoletni domownik (według EPO)" : deliverySubject,
            SignatureImageDataUrl = imageDataUrl,
            SourceFile = fileName, SignatureInfo = signatureInfo,
            Category = "KartaEpo"
        };
    }

    public DeliveryEvent Parse(string xml, string fileName)
    {
        var doc = XDocument.Parse(xml, LoadOptions.None);
        var validation = doc.Root?.Name.LocalName == "ValidationEvidence";
        var business = Node(doc, "TrescDokumentu") != null && Value(doc, "TytulDokumentu").Contains("Potwierdzenie", StringComparison.OrdinalIgnoreCase);
        var code = business ? "BPOX" : Value(doc, "KodDowodu");
        if (code == "" && validation) code = "H.DW";
        if (code == "") code = Path.GetFileName(fileName).Split('_')[0];
        if (!Names.ContainsKey(code)) code = "NIEZNANY";

        var message = validation ? Value(doc, "IdPrzesylki") : business ? Value(doc, "IdentyfikatorWiadomosci") : Value(doc, "MessageIdentifier");
        var time = validation ? Value(doc, "DataWalidacji") : business ? Value(doc, "DataPrzekazaniaAdresatowi") : Value(doc, "EventTime");
        var sender = validation ? Value(doc, "NadawcaADE") : Identity(doc, business ? "DaneNadawcy" : "SenderDetails");
        var recipient = validation ? "" : Identity(doc, business ? "DaneAdresata" : "RecipientDetails");
        var receiver = validation ? "" : Identity(doc, "RecipientsDelegateDetails");
        var errorCode = validation ? Value(doc, "Kod") : Value(doc, "KodBledu");
        var errorDescription = validation ? Value(doc, "Opis") : Value(doc, "OpisBledu");
        var affectedFiles = validation ? Node(doc, "Pliki")?.Descendants()
            .Where(x => x.Name.LocalName == "NazwaPliku").Select(x => x.Value.Trim()).Where(x => x != "").ToArray() ?? Array.Empty<string>() : Array.Empty<string>();
        if (affectedFiles.Length > 0) errorDescription += " | Pliki wskazane w dowodzie: " + string.Join(", ", affectedFiles);

        var signature = Node(doc, "Signature") != null || Node(doc, "X509Certificate") != null;
        var signatureInfo = signature ? "Wykryto elementy podpisu XML. Nie wykonano weryfikacji kryptograficznej." : "Nie wykryto podpisu XML.";
        if (validation && Value(doc, "Podpis") != "") signatureInfo = "Informacja z dokumentu: " + Value(doc, "Podpis") + ". Nie wykonano weryfikacji kryptograficznej.";
        var issuer = SignatureMetadata(doc, "Wystawca");
        if (issuer != "") signatureInfo += " Wystawca według XML: " + issuer;

        // Nie wyliczamy skutku prawnego z samego upływu czasu.
        // Rozpoznajemy wyłącznie jawne oznaczenia w dowodzie źródłowym.
        var fictionNode = doc.Descendants().FirstOrDefault(x => new[] { "FikcjaDoreczenia", "DoreczenieFikcyjne", "DeemedDelivery" }.Contains(x.Name.LocalName, StringComparer.OrdinalIgnoreCase));
        var fictionFlag = fictionNode != null && new[] { "true", "1", "tak", "yes" }.Contains(fictionNode.Value.Trim(), StringComparer.OrdinalIgnoreCase);
        var fictionDate = Value(doc, "DataFikcjiDoreczenia");
        if (fictionDate == "") fictionDate = Value(doc, "DeemedDeliveryDate");
        var fictionEvidence = fictionFlag || fictionDate != "";

        return new DeliveryEvent
        {
            Code = code, Name = Names.GetValueOrDefault(code, "Nieznany format"),
            EventId = validation ? Value(doc, "IdPotwierdzenia") : business ? Value(doc, "IdentyfikatorDowoduPotwierdzenia") : Value(doc, "EvidenceIdentifier"),
            MessageIdentifier = message, PurdeIdentifier = business ? message : "", EventTime = Date(time), SourceFile = fileName,
            SenderName = sender, RecipientName = recipient, ReceivedBy = receiver,
            ReceiverRole = receiver != "" ? "Osoba upoważniona" : "",
            ErrorCode = errorCode, ErrorDescription = errorDescription,
            Category = validation ? Value(doc, "TypDowodu") : "",
            IsError = validation || new[] { "A2", "B2", "B3", "D2", "D4", "E2", "H.DW" }.Contains(code),
            SignatureInfo = signatureInfo,
            HasDeemedDeliveryEvidence = fictionEvidence,
            DeemedDeliveryDateRaw = fictionDate,
            DeemedDeliverySource = fictionEvidence ? fileName : ""
        };
    }
}
