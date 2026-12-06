using System.Xml.Linq;
using eDorReport.Models;

namespace eDorReport.Services;

public class XmlParserService
{

    public DeliveryEvent Parse(
        string xmlContent,
        string fileName)
    {
        var doc = XDocument.Parse(xmlContent);

      var code = fileName.Split('_')[0];

var documentCode =
    GetValue(doc, "KodDowodu");
   
    var evidenceType =
    GetValue(doc, "TypDowodu");

  var senderDetails =
    doc.Descendants()
       .FirstOrDefault(x =>
           x.Name.LocalName == "SenderDetails");

var recipientDetails =
    doc.Descendants()
       .FirstOrDefault(x =>
           x.Name.LocalName == "RecipientDetails");

var senderName =
    GetPersonOrCompanyName(senderDetails);

var recipientName =
    GetPersonOrCompanyName(recipientDetails);

if (!string.IsNullOrWhiteSpace(documentCode))
{
    code = documentCode;
}

var errorCode =
    GetValue(doc, "Kod");

var errorDescription =
    GetValue(doc, "Opis");

var eventTimeText =
    GetValue(doc, "EventTime");

if (string.IsNullOrWhiteSpace(eventTimeText))
{
    eventTimeText =
        GetValue(doc, "DataWalidacji");
}

DateTime.TryParse(
    eventTimeText,
    out var eventTime);
        
           return new DeliveryEvent
{
    EventId =
        GetValue(doc, "EvidenceIdentifier"),

    MessageIdentifier =
        GetValue(doc, "MessageIdentifier"),

    Code = code,

    Name = GetName(code),

    EventTime = eventTime,

    Description =
        GetDescription(code),

    ErrorCode = errorCode,

    ErrorDescription = errorDescription,

Category = GetCategoryName(evidenceType),

SenderName = senderName,

RecipientName = recipientName,

    IsError =
        !string.IsNullOrWhiteSpace(errorCode)
};
    }

    private static string GetValue(
        XDocument doc,
        string localName)
    {
        return doc
            .Descendants()
            .FirstOrDefault(x =>
                x.Name.LocalName == localName)
            ?.Value
            ?? string.Empty;
    }

   private static string GetPersonOrCompanyName(
    XElement? parent)
{
    if (parent == null)
        return "";

    var identity =
        parent.Elements()
              .FirstOrDefault(x =>
                  x.Name.LocalName == "Identity");

    if (identity == null)
        return "";

    var legalName = identity
        .Descendants()
        .FirstOrDefault(x =>
            x.Name.LocalName == "Attribute"
            &&
            x.Attribute("FriendlyName")?.Value
                == "LegalName")
        ?.Elements()
        .FirstOrDefault()?.Value;

    if (!string.IsNullOrWhiteSpace(legalName))
        return legalName;

    var firstName = identity
        .Descendants()
        .FirstOrDefault(x =>
            x.Name.LocalName == "Attribute"
            &&
            x.Attribute("FriendlyName")?.Value
                == "FirstName")
        ?.Elements()
        .FirstOrDefault()?.Value;

    var familyName = identity
        .Descendants()
        .FirstOrDefault(x =>
            x.Name.LocalName == "Attribute"
            &&
            x.Attribute("FriendlyName")?.Value
                == "FamilyName")
        ?.Elements()
        .FirstOrDefault()?.Value;

    return $"{familyName} {firstName}".Trim();
}

private static string GetName(string code)
{
    return code switch
    {
        "A1" => "Nadanie przesyłki",
        "A2" => "Odrzucenie nadania",

        "B1" => "Akceptacja przekazania",
        "B2" => "Odrzucenie przekazania",
        "B3" => "Błąd przekazania",

        "D1" => "Przesyłka gotowa do odbioru",
        "D2" => "Błąd przygotowania do odbioru",
        "D3" => "Powiadomienie adresata",
        "D4" => "Błąd powiadomienia adresata",

        "E1" => "Odebranie przez adresata",
        "E2" => "Błąd dostarczenia",

        "H.DW" => "Odrzucenie przesyłki",

        _ => code
    };
}

private static string GetCategoryName(string category)
{
    return category switch
    {
        "TECHNICAL" => "Błąd techniczny",

        _ => category
    };
}


 private static string GetDescription(string code)
{
    return code switch
    {
        "A1" => "Przesyłka została przyjęta przez usługę e‑Doręczeń",

        "A2" => "Przesyłka została odrzucona przez usługę e‑Doręczeń",

        "B1" => "Przesyłka została poprawnie przyjęta przez usługę adresata",

        "B2" => "Przesyłka została odrzucona przez usługę adresata",

        "B3" => "Nie udało się przekazać przesyłki",

        "D1" => "Przesyłka została udostępniona do odbioru",

        "D2" => "Nie udało się przygotować przesyłki do odbioru",

        "D3" => "Adresat został powiadomiony o nowej przesyłce",

        "D4" => "Nie udało się powiadomić adresata",

        "E1" => "Adresat odebrał przesyłkę",

        "E2" => "Nie udało się dostarczyć przesyłki adresatowi",

        "H.DW" => "Przesyłka została odrzucona podczas walidacji",

        _ => ""
    };
}
}