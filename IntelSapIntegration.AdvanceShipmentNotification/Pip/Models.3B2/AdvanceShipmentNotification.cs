using System.Xml.Serialization;

namespace IntelSapIntegration.AdvanceShipmentNotification.Pip.Models._3B2;

[XmlRoot(ElementName = "Pip3B2AdvanceShipmentNotification")]
public class AdvanceShipmentNotification
{
    public AdvanceShipmentNotification()
    {
        AdvancedShipmentNotification = new AdvancedShipmentNotification();
        FromRole = new FromRole();
        GlobalDocumentFunctionCode = "";
        ThisDocumentGenerationDateTime = new ThisDocumentGenerationDateTime();
        ThisDocumentIdentifier = new ThisDocumentIdentifier();
        ToRole = new ToRole();
    }

    [XmlElement(ElementName = "AdvancedShipmentNotification")]
    public AdvancedShipmentNotification AdvancedShipmentNotification { get; set; }

    [XmlElement(ElementName = "fromRole")]
    public FromRole FromRole { get; set; }

    [XmlElement(ElementName = "GlobalDocumentFunctionCode")]
    public string GlobalDocumentFunctionCode { get; set; }

    [XmlElement(ElementName = "thisDocumentGenerationDateTime")]
    public ThisDocumentGenerationDateTime ThisDocumentGenerationDateTime { get; set; }

    [XmlElement(ElementName = "thisDocumentIdentifier")]
    public ThisDocumentIdentifier ThisDocumentIdentifier { get; set; }

    [XmlElement(ElementName = "toRole")]
    public ToRole ToRole { get; set; }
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

[XmlRoot(ElementName = "purchasedBy")]
public class PurchasedBy
{
    public PurchasedBy()
    {
        PartnerDescription = new PartnerDescription();
    }

    [XmlElement(ElementName = "PartnerDescription")]
	public PartnerDescription PartnerDescription { get; set; }
}

[XmlRoot(ElementName = "BuyingPartner")]
public class BuyingPartner
{
    public BuyingPartner()
    {
        PurchasedBy = new PurchasedBy();
    }

    [XmlElement(ElementName = "purchasedBy")]
	public PurchasedBy PurchasedBy { get; set; }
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

[XmlRoot(ElementName = "PartnerBusinessIdentification")]
public class PartnerBusinessIdentification
{
    public PartnerBusinessIdentification()
    {
        ProprietaryDomainIdentifier = "";
        ProprietaryIdentifierAuthority = "";
    }

    [XmlElement(ElementName = "ProprietaryBusinessIdentifier")]
	public int ProprietaryBusinessIdentifier { get; set; }

	[XmlElement(ElementName = "ProprietaryDomainIdentifier")]
	public string ProprietaryDomainIdentifier { get; set; }

	[XmlElement(ElementName = "ProprietaryIdentifierAuthority")]
	public string ProprietaryIdentifierAuthority { get; set; }
}

[XmlRoot(ElementName = "BusinessDescription")]
public class BusinessDescription
{
    public BusinessDescription()
    {
        GlobalBusinessIdentifier = "";
        BusinessName = new BusinessName();
        PartnerBusinessIdentification = new PartnerBusinessIdentification();
        GlobalSupplyChainCode = "";
    }

    [XmlElement(ElementName = "businessName")]
    public BusinessName BusinessName { get; set; }

    [XmlElement(ElementName = "GlobalBusinessIdentifier")]
    public string GlobalBusinessIdentifier { get; set; }

    [XmlElement(ElementName = "PartnerBusinessIdentification")]
	public PartnerBusinessIdentification PartnerBusinessIdentification { get; set; }

	[XmlElement(ElementName = "GlobalSupplyChainCode")]
	public string GlobalSupplyChainCode { get; set; }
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
        GlobalLocationIdentifier = "";
        PartnerLocationIdentification = new List<PartnerLocationIdentification>();
    }

    [XmlElement(ElementName = "GlobalLocationIdentifier")]
	public string GlobalLocationIdentifier { get; set; }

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

[XmlRoot(ElementName = "OriginatingPartner")]
public class OriginatingPartner
{
    public OriginatingPartner()
    {
        ShipFrom = new ShipFrom();
    }

    [XmlElement(ElementName = "shipFrom")]
	public ShipFrom ShipFrom { get; set; }
}

[XmlRoot(ElementName = "soldBy")]
public class SoldBy
{
    public SoldBy()
    {
        PartnerDescription = new PartnerDescription();
    }

    [XmlElement(ElementName = "PartnerDescription")]
	public PartnerDescription PartnerDescription { get; set; }
}

[XmlRoot(ElementName = "SellingPartner")]
public class SellingPartner
{
    public SellingPartner()
    {
        SoldBy = new SoldBy();
    }

    [XmlElement(ElementName = "soldBy")]
	public SoldBy SoldBy { get; set; }
}

[XmlRoot(ElementName = "numberOfShippingContainers")]
public class NumberOfShippingContainers
{
    [XmlElement(ElementName = "CountableAmount")]
	public int CountableAmount { get; set; }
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

[XmlRoot(ElementName = "ReceivingPartner")]
public class ReceivingPartner
{
    public ReceivingPartner()
    {
        ShipTo = new ShipTo();
    }

    [XmlElement(ElementName = "shipTo")]
	public ShipTo ShipTo { get; set; }
}

[XmlRoot(ElementName = "shipmentIdentifier")]
public class ShipmentIdentifier
{
    public ShipmentIdentifier()
    {
        ProprietaryReferenceIdentifier = "";
    }

    [XmlElement(ElementName = "ProprietaryReferenceIdentifier")]
	public string ProprietaryReferenceIdentifier { get; set; }
}

[XmlRoot(ElementName = "ShipmentTransportationEvent")]
public class ShipmentTransportationEvent
{
    public ShipmentTransportationEvent()
    {
        DateStamp = "";
        GlobalShipDateCode = "";
    }

    [XmlElement(ElementName = "DateStamp")]
	public string DateStamp { get; set; }

	[XmlElement(ElementName = "GlobalShipDateCode")]
	public string GlobalShipDateCode { get; set; }
}

[XmlRoot(ElementName = "primaryLotIdentifier")]
public class PrimaryLotIdentifier
{
    public PrimaryLotIdentifier()
    {
        ProprietaryReferenceIdentifier = "";
    }

    [XmlElement(ElementName = "ProprietaryReferenceIdentifier")]
	public string ProprietaryReferenceIdentifier { get; set; }
}

[XmlRoot(ElementName = "LotIdentification")]
public class LotIdentification
{
    public LotIdentification()
    {
        PrimaryLotIdentifier = new PrimaryLotIdentifier();
    }

    [XmlElement(ElementName = "primaryLotIdentifier")]
	public PrimaryLotIdentifier PrimaryLotIdentifier { get; set; }
}

[XmlRoot(ElementName = "LotQuantity")]
public class LotQuantity
{
    public LotQuantity()
    {
        GlobalLotQuantityClassificationCode = "";
        GlobalProductUnitOfMeasureCode = "";
    }

    [XmlElement(ElementName = "GlobalLotQuantityClassificationCode")]
	public string GlobalLotQuantityClassificationCode { get; set; }

	[XmlElement(ElementName = "GlobalProductUnitOfMeasureCode")]
	public string GlobalProductUnitOfMeasureCode { get; set; }

	[XmlElement(ElementName = "ProductQuantity")]
	public int ProductQuantity { get; set; }
}

[XmlRoot(ElementName = "LotShipReference")]
public class LotShipReference
{
    public LotShipReference()
    {
        LotIdentification = new LotIdentification();
        LotQuantity = new LotQuantity();
    }

    [XmlElement(ElementName = "LotIdentification")]
	public LotIdentification LotIdentification { get; set; }

	[XmlElement(ElementName = "LotQuantity")]
	public LotQuantity LotQuantity { get; set; }
}

[XmlRoot(ElementName = "shippedLotQuantity")]
public class ShippedLotQuantity
{

	[XmlElement(ElementName = "ProductQuantity")]
	public int ProductQuantity { get; set; }
}

[XmlRoot(ElementName = "DocumentSubLineLotShipReference")]
public class DocumentSubLineLotShipReference
{
    public DocumentSubLineLotShipReference()
    {
        GlobalDocumentReferenceTypeCode = "";
        LotShipReference = new LotShipReference();
        ShippedLotQuantity = new ShippedLotQuantity();
    }

    [XmlElement(ElementName = "GlobalDocumentReferenceTypeCode")]
	public string GlobalDocumentReferenceTypeCode { get; set; }

	[XmlElement(ElementName = "LineNumber")]
	public int LineNumber { get; set; }

	[XmlElement(ElementName = "LotShipReference")]
	public LotShipReference LotShipReference { get; set; }

	[XmlElement(ElementName = "ProprietaryDocumentIdentifier")]
	public int ProprietaryDocumentIdentifier { get; set; }

	[XmlElement(ElementName = "shippedLotQuantity")]
	public ShippedLotQuantity ShippedLotQuantity { get; set; }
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

[XmlRoot(ElementName = "shippedQuantity")]
public class ShippedQuantity
{

	[XmlElement(ElementName = "ProductQuantity")]
	public int ProductQuantity { get; set; }
}

[XmlRoot(ElementName = "ShippingContainerItem")]
public class ShippingContainerItem
{
    public ShippingContainerItem()
    {
        DocumentSubLineLotShipReference = new DocumentSubLineLotShipReference();
        GlobalProductUnitOfMeasureCode = "";
        IsContainsHazardousMaterial = new IsContainsHazardousMaterial();
        ProductIdentification = new ProductIdentification();
        ShippedQuantity = new ShippedQuantity();
    }

    [XmlElement(ElementName = "DocumentSubLineLotShipReference")]
	public DocumentSubLineLotShipReference DocumentSubLineLotShipReference { get; set; }

	[XmlElement(ElementName = "GlobalProductUnitOfMeasureCode")]
	public string GlobalProductUnitOfMeasureCode { get; set; }

	[XmlElement(ElementName = "isContainsHazardousMaterial")]
	public IsContainsHazardousMaterial IsContainsHazardousMaterial { get; set; }

	[XmlElement(ElementName = "ProductIdentification")]
	public ProductIdentification ProductIdentification { get; set; }

	[XmlElement(ElementName = "shippedQuantity")]
	public ShippedQuantity ShippedQuantity { get; set; }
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

[XmlRoot(ElementName = "transportedBy")]
public class TransportedBy
{
    public TransportedBy()
    {
        PartnerDescription = new PartnerDescription();
    }

    [XmlElement(ElementName = "PartnerDescription")]
	public PartnerDescription PartnerDescription { get; set; }
}

[XmlRoot(ElementName = "Shipment")]
public class Shipment
{
    public Shipment()
    {
        GlobalCarrierCode = "";
        GlobalShippingServiceLevelCode = "";
        NumberOfShippingContainers = new NumberOfShippingContainers();
        ReceivingPartner = new ReceivingPartner();
        ShipmentIdentifier = new ShipmentIdentifier();
        ShipmentTransportationEvent = new ShipmentTransportationEvent();
        ShippingContainer = new ShippingContainer();
        TransportedBy = new TransportedBy();
    }

    [XmlElement(ElementName = "GlobalCarrierCode")]
	public string GlobalCarrierCode { get; set; }

	[XmlElement(ElementName = "GlobalShippingServiceLevelCode")]
	public string GlobalShippingServiceLevelCode { get; set; }

	[XmlElement(ElementName = "numberOfShippingContainers")]
	public NumberOfShippingContainers NumberOfShippingContainers { get; set; }

	[XmlElement(ElementName = "ReceivingPartner")]
	public ReceivingPartner ReceivingPartner { get; set; }

	[XmlElement(ElementName = "shipmentIdentifier")]
	public ShipmentIdentifier ShipmentIdentifier { get; set; }

	[XmlElement(ElementName = "ShipmentTransportationEvent")]
	public ShipmentTransportationEvent ShipmentTransportationEvent { get; set; }

	[XmlElement(ElementName = "ShippingContainer")]
	public ShippingContainer ShippingContainer { get; set; }

	[XmlElement(ElementName = "transportedBy")]
	public TransportedBy TransportedBy { get; set; }
}

[XmlRoot(ElementName = "AdvancedShipmentNotification")]
public class AdvancedShipmentNotification
{
    public AdvancedShipmentNotification()
    {
        BuyingPartner = new BuyingPartner();
        OriginatingPartner = new OriginatingPartner();
        SellingPartner = new SellingPartner();
        Shipment = new Shipment();
    }

    [XmlElement(ElementName = "BuyingPartner")]
	public BuyingPartner BuyingPartner { get; set; }

	[XmlElement(ElementName = "OriginatingPartner")]
	public OriginatingPartner OriginatingPartner { get; set; }

	[XmlElement(ElementName = "SellingPartner")]
	public SellingPartner SellingPartner { get; set; }

	[XmlElement(ElementName = "Shipment")]
	public Shipment Shipment { get; set; }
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

	[XmlElement(ElementName = "CommunicationsNumber")]
	public double CommunicationsNumber { get; set; }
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

