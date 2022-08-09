using System.Xml.Serialization;

namespace IntelSapIntegration._3A13;

[XmlRoot(ElementName = "Pip3A13PurchaseOrderInformationNotification")]
public class PurchaseOrderInformationNotification
{
    [XmlElement(ElementName = "fromRole")]
    public FromRole FromRole { get; set; }

    [XmlElement(ElementName = "GlobalDocumentFunctionCode")]
    public string GlobalDocumentFunctionCode { get; set; }

    [XmlElement(ElementName = "PurchaseOrderInformation")]
    public PurchaseOrderInformation PurchaseOrderInformation { get; set; }

    [XmlElement(ElementName = "thisDocumentGenerationDateTime")]
    public ThisDocumentGenerationDateTime ThisDocumentGenerationDateTime { get; set; }

    [XmlElement(ElementName = "thisDocumentIdentifier")]
    public ThisDocumentIdentifier ThisDocumentIdentifier { get; set; }

    [XmlElement(ElementName = "toRole")]
    public ToRole ToRole { get; set; }
}

// Below are the elements that makeup the 3A13.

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
	public string CommunicationsNumber { get; set; }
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

	[XmlElement(ElementName = "PartnerBusinessIdentification")]
	public List<PartnerBusinessIdentification> PartnerBusinessIdentification { get; set; }

	[XmlElement(ElementName = "businessName")]
	public BusinessName BusinessName { get; set; }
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

	[XmlElement(ElementName = "BusinessDescription")]
	public BusinessDescription BusinessDescription { get; set; }

	[XmlElement(ElementName = "GlobalPartnerClassificationCode")]
	public string GlobalPartnerClassificationCode { get; set; }

	[XmlElement(ElementName = "PhysicalLocation")]
	public object PhysicalLocation { get; set; }
}

[XmlRoot(ElementName = "fromRole")]
public class FromRole
{

	[XmlElement(ElementName = "PartnerRoleDescription")]
	public PartnerRoleDescription PartnerRoleDescription { get; set; }
}

[XmlRoot(ElementName = "DocumentReference")]
public class DocumentReference
{

	[XmlElement(ElementName = "DateTimeStamp")]
	public string DateTimeStamp { get; set; }

	[XmlElement(ElementName = "GlobalDocumentReferenceTypeCode")]
	public string GlobalDocumentReferenceTypeCode { get; set; }

	[XmlElement(ElementName = "LineNumber")]
	public int LineNumber { get; set; }

	[XmlElement(ElementName = "ProprietaryDocumentIdentifier")]
	public double ProprietaryDocumentIdentifier { get; set; }
}

[XmlRoot(ElementName = "requestedQuantity")]
public class RequestedQuantity
{

	[XmlElement(ElementName = "ProductQuantity")]
	public double ProductQuantity { get; set; }
}

[XmlRoot(ElementName = "OrderQuantity")]
public class OrderQuantity
{

	[XmlElement(ElementName = "requestedQuantity")]
	public RequestedQuantity RequestedQuantity { get; set; }

	[XmlElement(ElementName = "remainingQuantity")]
	public RemainingQuantity RemainingQuantity { get; set; }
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

[XmlRoot(ElementName = "productLineItemNumber")]
public class ProductLineItemNumber
{

	[XmlElement(ElementName = "LineNumber")]
	public int LineNumber { get; set; }
}

[XmlRoot(ElementName = "currentDeliveryDate")]
public class CurrentDeliveryDate
{

	[XmlElement(ElementName = "DateStamp")]
	public string DateStamp { get; set; }
}

[XmlRoot(ElementName = "currentRequiredDeliveryDate")]
public class CurrentRequiredDeliveryDate
{

	[XmlElement(ElementName = "DateStamp")]
	public string DateStamp { get; set; }
}

[XmlRoot(ElementName = "remainingQuantity")]
public class RemainingQuantity
{

	[XmlElement(ElementName = "ProductQuantity")]
	public double ProductQuantity { get; set; }
}

[XmlRoot(ElementName = "productSubLineItemNumber")]
public class ProductSubLineItemNumber
{

	[XmlElement(ElementName = "LineNumber")]
	public int LineNumber { get; set; }
}

[XmlRoot(ElementName = "ProductSubLineItem")]
public class ProductSubLineItem
{

	[XmlElement(ElementName = "currentDeliveryDate")]
	public CurrentDeliveryDate CurrentDeliveryDate { get; set; }

	[XmlElement(ElementName = "currentRequiredDeliveryDate")]
	public CurrentRequiredDeliveryDate CurrentRequiredDeliveryDate { get; set; }

	[XmlElement(ElementName = "GlobalLineItemStatusCode")]
	public string GlobalLineItemStatusCode { get; set; }

	[XmlElement(ElementName = "OrderQuantity")]
	public OrderQuantity OrderQuantity { get; set; }

	[XmlElement(ElementName = "productSubLineItemNumber")]
	public ProductSubLineItemNumber ProductSubLineItemNumber { get; set; }
}

[XmlRoot(ElementName = "SpecialHandlingInstruction")]
public class SpecialHandlingInstruction
{

	[XmlElement(ElementName = "GlobalSpecialHandlingCode")]
	public string GlobalSpecialHandlingCode { get; set; }
}

[XmlRoot(ElementName = "PurchaseOrderReference")]
public class PurchaseOrderReference
{

	[XmlElement(ElementName = "SpecialHandlingInstruction")]
	public SpecialHandlingInstruction SpecialHandlingInstruction { get; set; }
}

[XmlRoot(ElementName = "PartnerBusinessIdentification")]
public class PartnerBusinessIdentification
{

	[XmlElement(ElementName = "ProprietaryBusinessIdentifier")]
	public string ProprietaryBusinessIdentifier { get; set; }

	[XmlElement(ElementName = "ProprietaryDomainIdentifier")]
	public string ProprietaryDomainIdentifier { get; set; }

	[XmlElement(ElementName = "ProprietaryIdentifierAuthority")]
	public string ProprietaryIdentifierAuthority { get; set; }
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

	[XmlElement(ElementName = "PartnerLocationIdentification")]
	public PartnerLocationIdentification PartnerLocationIdentification { get; set; }
}

[XmlRoot(ElementName = "shipTo")]
public class ShipTo
{

	[XmlElement(ElementName = "PartnerDescription")]
	public PartnerDescription PartnerDescription { get; set; }
}

[XmlRoot(ElementName = "ProductLineItem")]
public class ProductLineItem
{

	[XmlElement(ElementName = "DocumentReference")]
	public DocumentReference DocumentReference { get; set; }

	[XmlElement(ElementName = "GlobalLineItemStatusCode")]
	public string GlobalLineItemStatusCode { get; set; }

	[XmlElement(ElementName = "GlobalProductUnitOfMeasureCode")]
	public string GlobalProductUnitOfMeasureCode { get; set; }

	[XmlElement(ElementName = "GlobalPurchaseOrderFillPriorityCode")]
	public string GlobalPurchaseOrderFillPriorityCode { get; set; }

	[XmlElement(ElementName = "OrderQuantity")]
	public OrderQuantity OrderQuantity { get; set; }

	[XmlElement(ElementName = "ProductIdentification")]
	public ProductIdentification ProductIdentification { get; set; }

	[XmlElement(ElementName = "productLineItemNumber")]
	public ProductLineItemNumber ProductLineItemNumber { get; set; }

	[XmlElement(ElementName = "ProductSubLineItem")]
	public ProductSubLineItem ProductSubLineItem { get; set; }

	[XmlElement(ElementName = "PurchaseOrderReference")]
	public PurchaseOrderReference PurchaseOrderReference { get; set; }

	[XmlElement(ElementName = "shipTo")]
	public ShipTo ShipTo { get; set; }
}

[XmlRoot(ElementName = "purchaseOrderDate")]
public class PurchaseOrderDate
{

	[XmlElement(ElementName = "DateStamp")]
	public string DateStamp { get; set; }
}

[XmlRoot(ElementName = "purchaseOrderIdentifier")]
public class PurchaseOrderIdentifier
{

	[XmlElement(ElementName = "ProprietaryDocumentIdentifier")]
	public double ProprietaryDocumentIdentifier { get; set; }
}

[XmlRoot(ElementName = "businessName")]
public class BusinessName
{

	[XmlElement(ElementName = "FreeFormText")]
	public int FreeFormText { get; set; }
}

[XmlRoot(ElementName = "soldBy")]
public class SoldBy
{

	[XmlElement(ElementName = "PartnerRoleDescription")]
	public PartnerRoleDescription PartnerRoleDescription { get; set; }
}

[XmlRoot(ElementName = "PurchaseOrderInformation")]
public class PurchaseOrderInformation
{

	[XmlElement(ElementName = "GlobalHeaderStatusCode")]
	public string GlobalHeaderStatusCode { get; set; }

	[XmlElement(ElementName = "GlobalPurchaseOrderTypeCode")]
	public string GlobalPurchaseOrderTypeCode { get; set; }

	[XmlElement(ElementName = "ProductLineItem")]
	public ProductLineItem ProductLineItem { get; set; }

	[XmlElement(ElementName = "purchaseOrderDate")]
	public PurchaseOrderDate PurchaseOrderDate { get; set; }

	[XmlElement(ElementName = "purchaseOrderIdentifier")]
	public PurchaseOrderIdentifier PurchaseOrderIdentifier { get; set; }

	[XmlElement(ElementName = "shipTo")]
	public ShipTo ShipTo { get; set; }

	[XmlElement(ElementName = "soldBy")]
	public SoldBy SoldBy { get; set; }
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

