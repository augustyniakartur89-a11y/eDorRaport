namespace eDorReport.Models;
public class DeliveryEvent {
 public string Code {get;set;}="";
 public string Name {get;set;}="";
 public string EventId {get;set;}="";
 public string PuhTrackingNumber {get;set;}="";
 public string ShipmentNumber {get;set;}="";
 public string PurdeIdentifier {get;set;}="";
 public string MessageIdentifier {get;set;}="";
 public string SenderName {get;set;}="";
 public string RecipientName {get;set;}="";
 public string ReceivedBy {get;set;}="";
 public string ReceiverRole {get;set;}="";
 public DateTimeOffset? EventTime {get;set;}
 public string SourceFile {get;set;}="";
 public string SignatureInfo {get;set;}="";
 public string SignatureImageDataUrl {get;set;}="";
 public string ErrorCode {get;set;}="";
 public string ErrorDescription {get;set;}="";
 public string Category {get;set;}="";
 public bool IsError {get;set;}
 public bool HasDeemedDeliveryEvidence {get;set;}
 public string DeemedDeliveryDateRaw {get;set;}="";
 public string DeemedDeliverySource {get;set;}="";
}
