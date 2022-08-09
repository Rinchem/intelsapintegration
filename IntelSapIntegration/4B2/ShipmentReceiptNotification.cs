using System.Xml.Serialization;

namespace IntelSapIntegration._4B2;

[XmlRoot(ElementName = "Pip4B2ShipmentReceiptNotification")]
public class ShipmentReceiptNotification
{
    [XmlElement(ElementName = "fromRole")]
    public FromRole FromRole { get; set; }

    [XmlElement(ElementName = "GlobalDocumentFunctionCode")]
    public string GlobalDocumentFunctionCode { get; set; }

    [XmlElement(ElementName = "ShipmentReceiptInformationResource")]
    public ShipmentReceiptInformationResource ShipmentReceiptInformationResource { get; set; }

    [XmlElement(ElementName = "thisDocumentGenerationDateTime")]
    public ThisDocumentGenerationDateTime ThisDocumentGenerationDateTime { get; set; }

    [XmlElement(ElementName = "thisDocumentIdentifier")]
    public ThisDocumentIdentifier ThisDocumentIdentifier { get; set; }

    [XmlElement(ElementName = "toRole")]
    public ToRole ToRole { get; set; }
}

[XmlRoot(ElementName = "contactName")]
public class ContactName
{

	[XmlElement(ElementName = "FreeFormText")]
	public string FreeFormText { get; set; }
}

[XmlRoot(ElementName = "telephoneNumber")]
public class TelephoneNumber
{

	[XmlElement(ElementName = "CommunicationsNumber")]
	public int CommunicationsNumber { get; set; }
}

[XmlRoot(ElementName = "ContactInformation")]
public class ContactInformation
{

	[XmlElement(ElementName = "contactName")]
	public ContactName ContactName { get; set; }

	[XmlElement(ElementName = "EmailAddress")]
	public string EmailAddress { get; set; }

	[XmlElement(ElementName = "telephoneNumber")]
	public TelephoneNumber TelephoneNumber { get; set; }
}

[XmlRoot(ElementName = "BusinessDescription")]
public class BusinessDescription
{

	[XmlElement(ElementName = "GlobalBusinessIdentifier")]
	public int GlobalBusinessIdentifier { get; set; }

	[XmlElement(ElementName = "GlobalSupplyChainCode")]
	public string GlobalSupplyChainCode { get; set; }

	[XmlElement(ElementName = "businessName")]
	public BusinessName BusinessName { get; set; }

	[XmlElement(ElementName = "PartnerBusinessIdentification")]
	public List<PartnerBusinessIdentification> PartnerBusinessIdentification { get; set; }
}

[XmlRoot(ElementName = "PartnerDescription")]
public class PartnerDescription
{

	[XmlElement(ElementName = "BusinessDescription")]
	public BusinessDescription BusinessDescription { get; set; }

	[XmlElement(ElementName = "GlobalPartnerClassificationCode")]
	public string GlobalPartnerClassificationCode { get; set; }

	[XmlElement(ElementName = "PhysicalLocation")]
	public PhysicalLocation PhysicalLocation { get; set; }
}

[XmlRoot(ElementName = "PartnerRoleDescription")]
public class PartnerRoleDescription
{

	[XmlElement(ElementName = "ContactInformation")]
	public ContactInformation ContactInformation { get; set; }

	[XmlElement(ElementName = "GlobalPartnerRoleClassificationCode")]
	public string GlobalPartnerRoleClassificationCode { get; set; }

	[XmlElement(ElementName = "PartnerDescription")]
	public PartnerDescription PartnerDescription { get; set; }
}

[XmlRoot(ElementName = "fromRole")]
public class FromRole
{

	[XmlElement(ElementName = "PartnerRoleDescription")]
	public PartnerRoleDescription PartnerRoleDescription { get; set; }
}

[XmlRoot(ElementName = "containerTotalCount")]
public class ContainerTotalCount
{

	[XmlElement(ElementName = "CountableAmount")]
	public int CountableAmount { get; set; }
}

[XmlRoot(ElementName = "freightReference")]
public class FreightReference
{

	[XmlElement(ElementName = "ProprietaryDocumentIdentifier")]
	public double ProprietaryDocumentIdentifier { get; set; }
}

[XmlRoot(ElementName = "receiptDate")]
public class ReceiptDate
{

	[XmlElement(ElementName = "DateTimeStamp")]
	public string DateTimeStamp { get; set; }
}

[XmlRoot(ElementName = "PartnerLocationIdentification")]
public class PartnerLocationIdentification
{

	[XmlElement(ElementName = "ProprietaryDomainIdentifier")]
	public string ProprietaryDomainIdentifier { get; set; }

	[XmlElement(ElementName = "ProprietaryIdentifierAuthority")]
	public string ProprietaryIdentifierAuthority { get; set; }

	[XmlElement(ElementName = "ProprietaryLocationIdentifier")]
	public string ProprietaryLocationIdentifier { get; set; }
}

[XmlRoot(ElementName = "PhysicalLocation")]
public class PhysicalLocation
{

	[XmlElement(ElementName = "GlobalLocationIdentifier")]
	public string GlobalLocationIdentifier { get; set; }

	[XmlElement(ElementName = "PartnerLocationIdentification")]
	public List<PartnerLocationIdentification> PartnerLocationIdentification { get; set; }
}

[XmlRoot(ElementName = "receivedBy")]
public class ReceivedBy
{

	[XmlElement(ElementName = "PartnerDescription")]
	public PartnerDescription PartnerDescription { get; set; }
}

[XmlRoot(ElementName = "businessName")]
public class BusinessName
{

	[XmlElement(ElementName = "FreeFormText")]
	public int FreeFormText { get; set; }
}

[XmlRoot(ElementName = "receivedFrom")]
public class ReceivedFrom
{

	[XmlElement(ElementName = "PartnerDescription")]
	public PartnerDescription PartnerDescription { get; set; }
}

[XmlRoot(ElementName = "shipmentIdentifier")]
public class ShipmentIdentifier
{

	[XmlElement(ElementName = "ProprietaryReferenceIdentifier")]
	public string ProprietaryReferenceIdentifier { get; set; }
}

[XmlRoot(ElementName = "DocumentSubLineReference")]
public class DocumentSubLineReference
{

	[XmlElement(ElementName = "GlobalDocumentReferenceTypeCode")]
	public string GlobalDocumentReferenceTypeCode { get; set; }

	[XmlElement(ElementName = "LineNumber")]
	public int LineNumber { get; set; }

	[XmlElement(ElementName = "ProprietaryDocumentIdentifier")]
	public double ProprietaryDocumentIdentifier { get; set; }
}

[XmlRoot(ElementName = "expiryDate")]
public class ExpiryDate
{

	[XmlElement(ElementName = "DateStamp")]
	public string DateStamp { get; set; }
}

[XmlRoot(ElementName = "receivedLot")]
public class ReceivedLot
{

	[XmlElement(ElementName = "ProprietaryLotIdentifier")]
	public string ProprietaryLotIdentifier { get; set; }
}

[XmlRoot(ElementName = "receivedLotQuantity")]
public class ReceivedLotQuantity
{

	[XmlElement(ElementName = "ProductQuantity")]
	public int ProductQuantity { get; set; }
}

[XmlRoot(ElementName = "LotReference")]
public class LotReference
{

	[XmlElement(ElementName = "expiryDate")]
	public ExpiryDate ExpiryDate { get; set; }

	[XmlElement(ElementName = "receivedLot")]
	public ReceivedLot ReceivedLot { get; set; }

	[XmlElement(ElementName = "receivedLotQuantity")]
	public ReceivedLotQuantity ReceivedLotQuantity { get; set; }
}

[XmlRoot(ElementName = "countryOfOrigin")]
public class CountryOfOrigin
{

	[XmlElement(ElementName = "GlobalCountryCode")]
	public string GlobalCountryCode { get; set; }
}

[XmlRoot(ElementName = "manufactureDate")]
public class ManufactureDate
{

	[XmlElement(ElementName = "DateStamp")]
	public string DateStamp { get; set; }
}

[XmlRoot(ElementName = "ManufacturerProfile")]
public class ManufacturerProfile
{

	[XmlElement(ElementName = "countryOfOrigin")]
	public CountryOfOrigin CountryOfOrigin { get; set; }

	[XmlElement(ElementName = "manufactureDate")]
	public ManufactureDate ManufactureDate { get; set; }
}

[XmlRoot(ElementName = "revisionIdentifier")]
public class RevisionIdentifier
{

	[XmlElement(ElementName = "FreeFormText")]
	public string FreeFormText { get; set; }
}

[XmlRoot(ElementName = "PartnerProductIdentification")]
public class PartnerProductIdentification
{

	[XmlElement(ElementName = "GlobalPartnerClassificationCode")]
	public string GlobalPartnerClassificationCode { get; set; }

	[XmlElement(ElementName = "ProprietaryProductIdentifier")]
	public string ProprietaryProductIdentifier { get; set; }

	[XmlElement(ElementName = "revisionIdentifier")]
	public RevisionIdentifier RevisionIdentifier { get; set; }
}

[XmlRoot(ElementName = "ProductIdentification")]
public class ProductIdentification
{

	[XmlElement(ElementName = "PartnerProductIdentification")]
	public PartnerProductIdentification PartnerProductIdentification { get; set; }
}

[XmlRoot(ElementName = "acceptedQuantity")]
public class AcceptedQuantity
{

	[XmlElement(ElementName = "ProductQuantity")]
	public int ProductQuantity { get; set; }
}

[XmlRoot(ElementName = "receivedQuantity")]
public class ReceivedQuantity
{

	[XmlElement(ElementName = "ProductQuantity")]
	public int ProductQuantity { get; set; }
}

[XmlRoot(ElementName = "QuantityInformation")]
public class QuantityInformation
{

	[XmlElement(ElementName = "acceptedQuantity")]
	public AcceptedQuantity AcceptedQuantity { get; set; }

	[XmlElement(ElementName = "receivedQuantity")]
	public ReceivedQuantity ReceivedQuantity { get; set; }
}

[XmlRoot(ElementName = "ShipmentReceiptNotificationLineItem")]
public class ShipmentReceiptNotificationLineItem
{

	[XmlElement(ElementName = "DocumentSubLineReference")]
	public DocumentSubLineReference DocumentSubLineReference { get; set; }

	[XmlElement(ElementName = "GlobalProductUnitOfMeasureCode")]
	public string GlobalProductUnitOfMeasureCode { get; set; }

	[XmlElement(ElementName = "LotReference")]
	public LotReference LotReference { get; set; }

	[XmlElement(ElementName = "ManufacturerProfile")]
	public ManufacturerProfile ManufacturerProfile { get; set; }

	[XmlElement(ElementName = "ProductIdentification")]
	public ProductIdentification ProductIdentification { get; set; }

	[XmlElement(ElementName = "QuantityInformation")]
	public QuantityInformation QuantityInformation { get; set; }
}

[XmlRoot(ElementName = "shipmentReceiptReportDateTime")]
public class ShipmentReceiptReportDateTime
{

	[XmlElement(ElementName = "DateTimeStamp")]
	public string DateTimeStamp { get; set; }
}

[XmlRoot(ElementName = "TrackingReference")]
public class TrackingReference
{

	[XmlElement(ElementName = "GlobalTrackingReferenceTypeCode")]
	public string GlobalTrackingReferenceTypeCode { get; set; }

	[XmlElement(ElementName = "ProprietaryShipmentTrackingIdentifier")]
	public double ProprietaryShipmentTrackingIdentifier { get; set; }
}

[XmlRoot(ElementName = "PartnerBusinessIdentification")]
public class PartnerBusinessIdentification
{

	[XmlElement(ElementName = "ProprietaryBusinessIdentifier")]
	public string ProprietaryBusinessIdentifier { get; set; }

	[XmlElement(ElementName = "ProprietaryDomainIdentifier")]
	public string ProprietaryDomainIdentifier { get; set; }
}

[XmlRoot(ElementName = "PartnerCompanyDescription")]
public class PartnerCompanyDescription
{

	[XmlElement(ElementName = "BusinessDescription")]
	public BusinessDescription BusinessDescription { get; set; }

	[XmlElement(ElementName = "GlobalPartnerClassificationCode")]
	public string GlobalPartnerClassificationCode { get; set; }
}

[XmlRoot(ElementName = "transportedBy")]
public class TransportedBy
{

	[XmlElement(ElementName = "PartnerCompanyDescription")]
	public PartnerCompanyDescription PartnerCompanyDescription { get; set; }
}

[XmlRoot(ElementName = "ShipmentReceiptInformationResource")]
public class ShipmentReceiptInformationResource
{

	[XmlElement(ElementName = "containerTotalCount")]
	public ContainerTotalCount ContainerTotalCount { get; set; }

	[XmlElement(ElementName = "freightReference")]
	public FreightReference FreightReference { get; set; }

	[XmlElement(ElementName = "receiptDate")]
	public ReceiptDate ReceiptDate { get; set; }

	[XmlElement(ElementName = "receivedBy")]
	public ReceivedBy ReceivedBy { get; set; }

	[XmlElement(ElementName = "receivedFrom")]
	public ReceivedFrom ReceivedFrom { get; set; }

	[XmlElement(ElementName = "shipmentIdentifier")]
	public ShipmentIdentifier ShipmentIdentifier { get; set; }

	[XmlElement(ElementName = "ShipmentReceiptNotificationLineItem")]
	public List<ShipmentReceiptNotificationLineItem> ShipmentReceiptNotificationLineItem { get; set; }

	[XmlElement(ElementName = "shipmentReceiptReportDateTime")]
	public ShipmentReceiptReportDateTime ShipmentReceiptReportDateTime { get; set; }

	[XmlElement(ElementName = "TrackingReference")]
	public List<TrackingReference> TrackingReference { get; set; }

	[XmlElement(ElementName = "transportedBy")]
	public TransportedBy TransportedBy { get; set; }
}

[XmlRoot(ElementName = "thisDocumentGenerationDateTime")]
public class ThisDocumentGenerationDateTime
{

	[XmlElement(ElementName = "DateTimeStamp")]
	public string DateTimeStamp { get; set; }
}

[XmlRoot(ElementName = "thisDocumentIdentifier")]
public class ThisDocumentIdentifier
{

	[XmlElement(ElementName = "ProprietaryDocumentIdentifier")]
	public string ProprietaryDocumentIdentifier { get; set; }
}

[XmlRoot(ElementName = "toRole")]
public class ToRole
{

	[XmlElement(ElementName = "PartnerRoleDescription")]
	public PartnerRoleDescription PartnerRoleDescription { get; set; }
}

