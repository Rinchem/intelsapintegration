using System.Xml.Serialization;

namespace IntelSapIntegration._3B13;

[XmlRoot(ElementName = "Pip3B12ShippingOrderConfirmation")]
public class ShippingOrderConfirmationNotification
{

    [XmlElement(ElementName = "fromRole")]
    public FromRole FromRole { get; set; }

    [XmlElement(ElementName = "GlobalDocumentFunctionCode")]
    public string GlobalDocumentFunctionCode { get; set; }

    [XmlElement(ElementName = "requestingDocumentDateTime")]
    public RequestingDocumentDateTime RequestingDocumentDateTime { get; set; }

    [XmlElement(ElementName = "requestingDocumentIdentifier")]
    public RequestingDocumentIdentifier RequestingDocumentIdentifier { get; set; }

    [XmlElement(ElementName = "ShippingOrder")]
    public ShippingOrder ShippingOrder { get; set; }

    [XmlElement(ElementName = "thisDocumentGenerationDateTime")]
    public ThisDocumentGenerationDateTime ThisDocumentGenerationDateTime { get; set; }

    [XmlElement(ElementName = "thisDocumentIdentifier")]
    public ThisDocumentIdentifier ThisDocumentIdentifier { get; set; }

    [XmlElement(ElementName = "toRole")]
    public ToRole ToRole { get; set; }
}

// Below are the elements that makeup the 3B13.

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
	public double CommunicationsNumber { get; set; }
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

[XmlRoot(ElementName = "requestingDocumentDateTime")]
public class RequestingDocumentDateTime
{

	[XmlElement(ElementName = "DateTimeStamp")]
	public string DateTimeStamp { get; set; }
}

[XmlRoot(ElementName = "requestingDocumentIdentifier")]
public class RequestingDocumentIdentifier
{

	[XmlElement(ElementName = "ProprietaryDocumentIdentifier")]
	public string ProprietaryDocumentIdentifier { get; set; }
}

[XmlRoot(ElementName = "OrderConfirmation")]
public class OrderConfirmation
{

	[XmlElement(ElementName = "GlobalShippingOrderStatusCode")]
	public string GlobalShippingOrderStatusCode { get; set; }
}

[XmlRoot(ElementName = "orderDateTime")]
public class OrderDateTime
{

	[XmlElement(ElementName = "DateTimeStamp")]
	public string DateTimeStamp { get; set; }
}

[XmlRoot(ElementName = "orderNumber")]
public class OrderNumber
{

	[XmlElement(ElementName = "ProprietaryDocumentIdentifier")]
	public int ProprietaryDocumentIdentifier { get; set; }
}

[XmlRoot(ElementName = "OrderInformation")]
public class OrderInformation
{

	[XmlElement(ElementName = "orderDateTime")]
	public OrderDateTime OrderDateTime { get; set; }

	[XmlElement(ElementName = "orderNumber")]
	public OrderNumber OrderNumber { get; set; }
}

[XmlRoot(ElementName = "DocumentReference")]
public class DocumentReference
{

	[XmlElement(ElementName = "GlobalDocumentReferenceTypeCode")]
	public string GlobalDocumentReferenceTypeCode { get; set; }

	[XmlElement(ElementName = "ProprietaryDocumentIdentifier")]
	public int ProprietaryDocumentIdentifier { get; set; }
}

[XmlRoot(ElementName = "isOrderToBeMerged")]
public class IsOrderToBeMerged
{

	[XmlElement(ElementName = "AffirmationIndicator")]
	public string AffirmationIndicator { get; set; }
}

[XmlRoot(ElementName = "RequestingOrderInformation")]
public class RequestingOrderInformation
{

	[XmlElement(ElementName = "DocumentReference")]
	public DocumentReference DocumentReference { get; set; }

	[XmlElement(ElementName = "isOrderToBeMerged")]
	public IsOrderToBeMerged IsOrderToBeMerged { get; set; }
}

[XmlRoot(ElementName = "isDutyPaidByShipper")]
public class IsDutyPaidByShipper
{

	[XmlElement(ElementName = "AffirmationIndicator")]
	public string AffirmationIndicator { get; set; }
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
	public List<PartnerLocationIdentification> PartnerLocationIdentification { get; set; }
}

[XmlRoot(ElementName = "shipVia")]
public class ShipVia
{

	[XmlElement(ElementName = "PartnerDescription")]
	public PartnerDescription PartnerDescription { get; set; }
}

[XmlRoot(ElementName = "RoutingInformation")]
public class RoutingInformation
{

	[XmlElement(ElementName = "SequenceNumber")]
	public int SequenceNumber { get; set; }

	[XmlElement(ElementName = "shipVia")]
	public ShipVia ShipVia { get; set; }
}

[XmlRoot(ElementName = "ShipmentInformation")]
public class ShipmentInformation
{

	[XmlElement(ElementName = "isDutyPaidByShipper")]
	public IsDutyPaidByShipper IsDutyPaidByShipper { get; set; }

	[XmlElement(ElementName = "RoutingInformation")]
	public RoutingInformation RoutingInformation { get; set; }
}

[XmlRoot(ElementName = "isContainsHazardousMaterial")]
public class IsContainsHazardousMaterial
{

	[XmlElement(ElementName = "AffirmationIndicator")]
	public string AffirmationIndicator { get; set; }
}

[XmlRoot(ElementName = "PartnerProductIdentification")]
public class PartnerProductIdentification
{

	[XmlElement(ElementName = "GlobalPartnerClassificationCode")]
	public string GlobalPartnerClassificationCode { get; set; }

	[XmlElement(ElementName = "ProprietaryProductIdentifier")]
	public string ProprietaryProductIdentifier { get; set; }
}

[XmlRoot(ElementName = "ProductIdentification")]
public class ProductIdentification
{

	[XmlElement(ElementName = "PartnerProductIdentification")]
	public PartnerProductIdentification PartnerProductIdentification { get; set; }
}

[XmlRoot(ElementName = "confirmedQuantity")]
public class ConfirmedQuantity
{

	[XmlElement(ElementName = "ProductQuantity")]
	public int ProductQuantity { get; set; }
}

[XmlRoot(ElementName = "requestedQuantity")]
public class RequestedQuantity
{

	[XmlElement(ElementName = "ProductQuantity")]
	public int ProductQuantity { get; set; }
}

[XmlRoot(ElementName = "QuantityInformation")]
public class QuantityInformation
{

	[XmlElement(ElementName = "confirmedQuantity")]
	public ConfirmedQuantity ConfirmedQuantity { get; set; }

	[XmlElement(ElementName = "requestedQuantity")]
	public RequestedQuantity RequestedQuantity { get; set; }
}

[XmlRoot(ElementName = "ShipmentLineItem")]
public class ShipmentLineItem
{

	[XmlElement(ElementName = "GlobalProductUnitOfMeasureCode")]
	public string GlobalProductUnitOfMeasureCode { get; set; }

	[XmlElement(ElementName = "isContainsHazardousMaterial")]
	public IsContainsHazardousMaterial IsContainsHazardousMaterial { get; set; }

	[XmlElement(ElementName = "LineNumber")]
	public int LineNumber { get; set; }

	[XmlElement(ElementName = "OrderConfirmation")]
	public OrderConfirmation OrderConfirmation { get; set; }

	[XmlElement(ElementName = "ProductIdentification")]
	public ProductIdentification ProductIdentification { get; set; }

	[XmlElement(ElementName = "QuantityInformation")]
	public QuantityInformation QuantityInformation { get; set; }
}

[XmlRoot(ElementName = "ShippingOrder")]
public class ShippingOrder
{

	[XmlElement(ElementName = "OrderConfirmation")]
	public OrderConfirmation OrderConfirmation { get; set; }

	[XmlElement(ElementName = "OrderInformation")]
	public OrderInformation OrderInformation { get; set; }

	[XmlElement(ElementName = "RequestingOrderInformation")]
	public RequestingOrderInformation RequestingOrderInformation { get; set; }

	[XmlElement(ElementName = "ShipmentInformation")]
	public ShipmentInformation ShipmentInformation { get; set; }

	[XmlElement(ElementName = "ShipmentLineItem")]
	public List<ShipmentLineItem> ShipmentLineItem { get; set; }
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

