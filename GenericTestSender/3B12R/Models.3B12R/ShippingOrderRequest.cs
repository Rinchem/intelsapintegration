using System.Xml.Serialization;

namespace _3B12R.TestSender._3B12R.Models._3B12R;

[XmlRoot(ElementName = "Pip3B12ShippingOrderRequest")]
public class ShippingOrderRequest
{
    public ShippingOrderRequest()
    {
        FromRole = new FromRole();
        GlobalDocumentFunctionCode = "";
        ShippingOrder = new ShippingOrder();
        ThisDocumentGenerationDateTime = new ThisDocumentGenerationDateTime();
        ThisDocumentIdentifier = new ThisDocumentIdentifier();
        ToRole = new ToRole();
    }

    [XmlElement(ElementName = "fromRole")]
    public FromRole FromRole { get; set; }

    [XmlElement(ElementName = "GlobalDocumentFunctionCode")]
    public string GlobalDocumentFunctionCode { get; set; }

    [XmlElement(ElementName = "ShippingOrder")]
    public ShippingOrder ShippingOrder { get; set; }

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
    public ContactName()
    {
        FreeFormText = "";
    }

    [XmlElement(ElementName = "FreeFormText")]
    public string FreeFormText { get; set; }
}

[XmlRoot(ElementName = "telephoneNumber")]
public class TelephoneNumber
{
    public TelephoneNumber()
    {
        CommunicationsNumber = "";
    }

    [XmlElement(ElementName = "CommunicationsNumber")]
    public string CommunicationsNumber { get; set; }
}

[XmlRoot(ElementName = "ContactInformation")]
public class ContactInformation
{
    public ContactInformation()
    {
        ContactName = new ContactName();
        EmailAddress = "";
        TelephoneNumber = new TelephoneNumber();
    }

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
    public BusinessDescription()
    {
        GlobalSupplyChainCode = "";
        BusinessName = new BusinessName();
    }

    [XmlElement(ElementName = "GlobalBusinessIdentifier")]
    public int GlobalBusinessIdentifier { get; set; }

    [XmlElement(ElementName = "GlobalSupplyChainCode")]
    public string GlobalSupplyChainCode { get; set; }

    [XmlElement(ElementName = "businessName")]
    public BusinessName BusinessName { get; set; }
}

[XmlRoot(ElementName = "PartnerDescription")]
public class PartnerDescription
{
    public PartnerDescription()
    {
        BusinessDescription = new BusinessDescription();
        GlobalPartnerClassificationCode = "";
        PhysicalLocation = new PhysicalLocation();
    }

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
    public PartnerRoleDescription()
    {
        ContactInformation = new ContactInformation();
        GlobalPartnerRoleClassificationCode = "";
        PartnerDescription = new PartnerDescription();
    }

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
    public FromRole()
    {
        PartnerRoleDescription = new PartnerRoleDescription();
    }

    [XmlElement(ElementName = "PartnerRoleDescription")]
    public PartnerRoleDescription PartnerRoleDescription { get; set; }
}

[XmlRoot(ElementName = "orderDateTime")]
public class OrderDateTime
{
    public OrderDateTime()
    {
        DateTimeStamp = "";
    }

    [XmlElement(ElementName = "DateTimeStamp")]
    public string DateTimeStamp { get; set; }
}

[XmlRoot(ElementName = "orderNumber")]
public class OrderNumber
{

    [XmlElement(ElementName = "ProprietaryDocumentIdentifier")]
    public string ProprietaryDocumentIdentifier { get; set; }
}

[XmlRoot(ElementName = "OrderInformation")]
public class OrderInformation
{
    public OrderInformation()
    {
        OrderDateTime = new OrderDateTime();
        OrderNumber = new OrderNumber();
    }

    [XmlElement(ElementName = "orderDateTime")]
    public OrderDateTime OrderDateTime { get; set; }

    [XmlElement(ElementName = "orderNumber")]
    public OrderNumber OrderNumber { get; set; }
}

[XmlRoot(ElementName = "DocumentReference")]
public class DocumentReference
{
    public DocumentReference()
    {
        GlobalDocumentReferenceTypeCode = "";
    }

    [XmlElement(ElementName = "GlobalDocumentReferenceTypeCode")]
    public string GlobalDocumentReferenceTypeCode { get; set; }

    [XmlElement(ElementName = "ProprietaryDocumentIdentifier")]
    public int ProprietaryDocumentIdentifier { get; set; }

    [XmlElement(ElementName = "LineNumber")]
    public int LineNumber { get; set; }
}

[XmlRoot(ElementName = "isOrderToBeMerged")]
public class IsOrderToBeMerged
{
    public IsOrderToBeMerged()
    {
        AffirmationIndicator = "";
    }

    [XmlElement(ElementName = "AffirmationIndicator")]
    public string AffirmationIndicator { get; set; }
}

[XmlRoot(ElementName = "RequestingOrderInformation")]
public class RequestingOrderInformation
{
    public RequestingOrderInformation()
    {
        DocumentReference = new DocumentReference();
        IsOrderToBeMerged = new IsOrderToBeMerged();
    }

    [XmlElement(ElementName = "DocumentReference")]
    public DocumentReference DocumentReference { get; set; }

    [XmlElement(ElementName = "isOrderToBeMerged")]
    public IsOrderToBeMerged IsOrderToBeMerged { get; set; }
}

[XmlRoot(ElementName = "ShipDate")]
public class ShipDate
{
    public ShipDate()
    {
        DateStamp = "";
        GlobalShipDateCode = "";
    }

    [XmlElement(ElementName = "DateStamp")]
    public string DateStamp { get; set; }

    [XmlElement(ElementName = "GlobalShipDateCode")]
    public string GlobalShipDateCode { get; set; }
}

[XmlRoot(ElementName = "requestedShipDate")]
public class RequestedShipDate
{
    public RequestedShipDate()
    {
        ShipDate = new ShipDate();
    }

    [XmlElement(ElementName = "ShipDate")]
    public ShipDate ShipDate { get; set; }
}

[XmlRoot(ElementName = "DateInformation")]
public class DateInformation
{
    public DateInformation()
    {
        RequestedShipDate = new RequestedShipDate();
    }

    [XmlElement(ElementName = "requestedShipDate")]
    public RequestedShipDate RequestedShipDate { get; set; }
}

[XmlRoot(ElementName = "isDutyPaidByShipper")]
public class IsDutyPaidByShipper
{
    public IsDutyPaidByShipper()
    {
        AffirmationIndicator = "";
    }

    [XmlElement(ElementName = "AffirmationIndicator")]
    public string AffirmationIndicator { get; set; }
}

[XmlRoot(ElementName = "RoutingInformation")]
public class RoutingInformation
{

    [XmlElement(ElementName = "SequenceNumber")]
    public int SequenceNumber { get; set; }
}

[XmlRoot(ElementName = "businessName")]
public class BusinessName
{
    public BusinessName()
    {
        FreeFormText = "";
    }

    [XmlElement(ElementName = "FreeFormText")]
    public string FreeFormText { get; set; }
}

[XmlRoot(ElementName = "PartnerLocationIdentification")]
public class PartnerLocationIdentification
{
    public PartnerLocationIdentification()
    {
        ProprietaryDomainIdentifier = "";
        ProprietaryIdentifierAuthority = "";
        ProprietaryLocationIdentifier = "";
    }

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
    public PhysicalLocation()
    {
        PartnerLocationIdentification = new List<PartnerLocationIdentification>();
    }

    [XmlElement(ElementName = "PartnerLocationIdentification")]
    public List<PartnerLocationIdentification> PartnerLocationIdentification { get; set; }
}

[XmlRoot(ElementName = "shipFrom")]
public class ShipFrom
{
    public ShipFrom()
    {
        PartnerDescription = new PartnerDescription();
    }

    [XmlElement(ElementName = "PartnerDescription")]
    public PartnerDescription PartnerDescription { get; set; }
}

[XmlRoot(ElementName = "shipTo")]
public class ShipTo
{
    public ShipTo()
    {
        PartnerDescription = new PartnerDescription();
    }

    [XmlElement(ElementName = "PartnerDescription")]
    public PartnerDescription PartnerDescription { get; set; }
}

[XmlRoot(ElementName = "ShipmentInformation")]
public class ShipmentInformation
{
    public ShipmentInformation()
    {
        DateInformation = new DateInformation();
        IsDutyPaidByShipper = new IsDutyPaidByShipper();
        RoutingInformation = new RoutingInformation();
        ShipFrom = new ShipFrom();
        ShipTo = new ShipTo();
    }

    [XmlElement(ElementName = "DateInformation")]
    public DateInformation DateInformation { get; set; }

    [XmlElement(ElementName = "isDutyPaidByShipper")]
    public IsDutyPaidByShipper IsDutyPaidByShipper { get; set; }

    [XmlElement(ElementName = "RoutingInformation")]
    public RoutingInformation RoutingInformation { get; set; }

    [XmlElement(ElementName = "shipFrom")]
    public ShipFrom ShipFrom { get; set; }

    [XmlElement(ElementName = "shipTo")]
    public ShipTo ShipTo { get; set; }
}

[XmlRoot(ElementName = "isContainsHazardousMaterial")]
public class IsContainsHazardousMaterial
{
    public IsContainsHazardousMaterial()
    {
        AffirmationIndicator = "";
    }

    [XmlElement(ElementName = "AffirmationIndicator")]
    public string AffirmationIndicator { get; set; }
}

[XmlRoot(ElementName = "PartnerProductIdentification")]
public class PartnerProductIdentification
{
    public PartnerProductIdentification()
    {
        GlobalPartnerClassificationCode = "";
        ProprietaryProductIdentifier = "";
    }

    [XmlElement(ElementName = "GlobalPartnerClassificationCode")]
    public string GlobalPartnerClassificationCode { get; set; }

    [XmlElement(ElementName = "ProprietaryProductIdentifier")]
    public string ProprietaryProductIdentifier { get; set; }
}

[XmlRoot(ElementName = "ProductIdentification")]
public class ProductIdentification
{
    public ProductIdentification()
    {
        PartnerProductIdentification = new PartnerProductIdentification();
    }

    [XmlElement(ElementName = "PartnerProductIdentification")]
    public PartnerProductIdentification PartnerProductIdentification { get; set; }
}

[XmlRoot(ElementName = "requestedQuantity")]
public class RequestedQuantity
{

    [XmlElement(ElementName = "ProductQuantity")]
    public double ProductQuantity { get; set; }
}

[XmlRoot(ElementName = "QuantityInformation")]
public class QuantityInformation
{
    public QuantityInformation()
    {
        RequestedQuantity = new RequestedQuantity();
    }

    [XmlElement(ElementName = "requestedQuantity")]
    public RequestedQuantity RequestedQuantity { get; set; }
}

[XmlRoot(ElementName = "requestedLot")]
public class RequestedLot
{
    public RequestedLot()
    {
        ProprietaryLotIdentifier = "";
    }

    [XmlElement(ElementName = "ProprietaryLotIdentifier")]
    public string ProprietaryLotIdentifier { get; set; }
}

[XmlRoot(ElementName = "requestedLotQuantity")]
public class RequestedLotQuantity
{

    [XmlElement(ElementName = "ProductQuantity")]
    public double ProductQuantity { get; set; }
}

[XmlRoot(ElementName = "LotReference")]
public class LotReference
{
    public LotReference()
    {
        RequestedLot = new RequestedLot();
        RequestedLotQuantity = new RequestedLotQuantity();
    }

    [XmlElement(ElementName = "requestedLot")]
    public RequestedLot RequestedLot { get; set; }

    [XmlElement(ElementName = "requestedLotQuantity")]
    public RequestedLotQuantity RequestedLotQuantity { get; set; }
}

[XmlRoot(ElementName = "subLineNumber")]
public class SubLineNumber
{

    [XmlElement(ElementName = "LineNumber")]
    public int LineNumber { get; set; }
}

[XmlRoot(ElementName = "RequestingOrderLineItemReference")]
public class RequestingOrderLineItemReference
{
    public RequestingOrderLineItemReference()
    {
        DocumentReference = new DocumentReference();
        SubLineNumber = new SubLineNumber();
    }

    [XmlElement(ElementName = "DocumentReference")]
    public DocumentReference DocumentReference { get; set; }

    [XmlElement(ElementName = "subLineNumber")]
    public SubLineNumber SubLineNumber { get; set; }
}

[XmlRoot(ElementName = "ShippingContainerItem")]
public class ShippingContainerItem
{
    public ShippingContainerItem()
    {
        LotReference = new LotReference();
        QuantityInformation = new QuantityInformation();
        RequestingOrderLineItemReference = new RequestingOrderLineItemReference();
    }

    [XmlElement(ElementName = "LotReference")]
    public LotReference LotReference { get; set; }

    [XmlElement(ElementName = "QuantityInformation")]
    public QuantityInformation QuantityInformation { get; set; }

    [XmlElement(ElementName = "RequestingOrderLineItemReference")]
    public RequestingOrderLineItemReference RequestingOrderLineItemReference { get; set; }
}

[XmlRoot(ElementName = "ShippingContainer")]
public class ShippingContainer
{
    public ShippingContainer()
    {
        ShippingContainerItem = new List<ShippingContainerItem>();
    }

    [XmlElement(ElementName = "ShippingContainerItem")]
    public List<ShippingContainerItem> ShippingContainerItem { get; set; }
}

[XmlRoot(ElementName = "ShipmentLineItem")]
public class ShipmentLineItem
{
    public ShipmentLineItem()
    {
        GlobalProductUnitOfMeasureCode = "";
        IsContainsHazardousMaterial = new IsContainsHazardousMaterial();
        ProductIdentification = new ProductIdentification();
        QuantityInformation = new QuantityInformation();
        ShippingContainer = new ShippingContainer();
    }

    [XmlElement(ElementName = "GlobalProductUnitOfMeasureCode")]
    public string GlobalProductUnitOfMeasureCode { get; set; }

    [XmlElement(ElementName = "isContainsHazardousMaterial")]
    public IsContainsHazardousMaterial IsContainsHazardousMaterial { get; set; }

    [XmlElement(ElementName = "LineNumber")]
    public int LineNumber { get; set; }

    [XmlElement(ElementName = "ProductIdentification")]
    public ProductIdentification ProductIdentification { get; set; }

    [XmlElement(ElementName = "QuantityInformation")]
    public QuantityInformation QuantityInformation { get; set; }

    [XmlElement(ElementName = "ShippingContainer")]
    public ShippingContainer ShippingContainer { get; set; }
}

[XmlRoot(ElementName = "ShippingOrder")]
public class ShippingOrder
{
    public ShippingOrder()
    {
        OrderInformation = new OrderInformation();
        RequestingOrderInformation = new RequestingOrderInformation();
        ShipmentInformation = new ShipmentInformation();
        ShipmentLineItem = new List<ShipmentLineItem>();
    }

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
    public ThisDocumentGenerationDateTime()
    {
        DateTimeStamp = "";
    }

    [XmlElement(ElementName = "DateTimeStamp")]
    public string DateTimeStamp { get; set; }
}

[XmlRoot(ElementName = "thisDocumentIdentifier")]
public class ThisDocumentIdentifier
{
    public ThisDocumentIdentifier()
    {
        ProprietaryDocumentIdentifier = "";
    }

    [XmlElement(ElementName = "ProprietaryDocumentIdentifier")]
    public string ProprietaryDocumentIdentifier { get; set; }
}

[XmlRoot(ElementName = "toRole")]
public class ToRole
{
    public ToRole()
    {
        PartnerRoleDescription = new PartnerRoleDescription();
    }

    [XmlElement(ElementName = "PartnerRoleDescription")]
    public PartnerRoleDescription PartnerRoleDescription { get; set; }
}

