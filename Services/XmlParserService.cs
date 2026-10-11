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

        return new DeliveryEvent
        {
            EventId =
                GetValue(doc, "EvidenceIdentifier"),

            MessageIdentifier =
                GetValue(doc, "MessageIdentifier"),

            Code = code,

            Name = GetName(code),

            EventTime =
                DateTime.Parse(
                    GetValue(doc, "EventTime")),

            Description =
                GetDescription(code)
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

    private static string GetName(
        string code)
    {
        return code switch
        {
            "A1" => "Potwierdzenie wysłania",
            "B1" => "Potwierdzenie nadania",
            "D3" => "Udostępnienie adresatowi",
            "D1" => "Doręczenie",
            "E1" => "Odebranie",
            _ => code
        };
    }

    private static string GetDescription(
        string code)
    {
        return code switch
        {
            "A1" => "Przesyłka została przyjęta",
            "B1" => "Potwierdzenie nadania",
            "D3" => "Udostępniono adresatowi",
            "D1" => "Doręczenie lub fikcja doręczenia",
            "E1" => "Adresat odebrał przesyłkę",
            _ => ""
        };
    }
}