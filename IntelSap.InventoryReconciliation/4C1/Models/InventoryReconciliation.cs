using System.Xml.Serialization;

namespace IntelSap.InventoryReconciliation._4C1.Models;

[XmlRoot(ElementName = "Pip4C1InventoryReconciliation")]
public class InventoryReconciliation
{
    public override string ToString() => this.ToStringFromPayload();

    public InventoryReconciliation()
    {
        FromRole = new FromRole();
        GlobalDocumentFunctionCode = "";
        InventoryReport = new InventoryReport();
        ThisDocumentGenerationDateTime = new ThisDocumentGenerationDateTime();
        ThisDocumentIdentifier = new ThisDocumentIdentifier();
        ToRole = new ToRole();
    }

    [XmlElement(ElementName = "fromRole")] public FromRole FromRole { get; set; }

    [XmlElement(ElementName = "GlobalDocumentFunctionCode")]
    public string? GlobalDocumentFunctionCode { get; set; }

    [XmlElement(ElementName = "InventoryReport")]
    public InventoryReport InventoryReport { get; set; }

    [XmlElement(ElementName = "thisDocumentGenerationDateTime")]
    public ThisDocumentGenerationDateTime ThisDocumentGenerationDateTime { get; set; }

    [XmlElement(ElementName = "thisDocumentIdentifier")]
    public ThisDocumentIdentifier ThisDocumentIdentifier { get; set; }

    [XmlElement(ElementName = "toRole")] public ToRole ToRole { get; set; }
}

[XmlRoot(ElementName = "contactName")]
public class ContactName
{
    public ContactName() => FreeFormText = "";

    [XmlElement(ElementName = "FreeFormText")]
    public string? FreeFormText { get; set; }
}

[XmlRoot(ElementName = "businessName")]
public class BusinessName
{
    public BusinessName() => FreeFormText = "";

    [XmlElement(ElementName = "FreeFormText")]
    public string FreeFormText { get; set; }
}

[XmlRoot(ElementName = "facsimileNumber")]
public class FacsimileNumber
{
    public FacsimileNumber() => CommunicationsNumber = "";

    [XmlElement(ElementName = "CommunicationsNumber")]
    public string CommunicationsNumber { get; set; }
}

[XmlRoot(ElementName = "telephoneNumber")]
public class TelephoneNumber
{
    public TelephoneNumber() => CommunicationsNumber = "";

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
        FacsimileNumber = new FacsimileNumber();
        TelephoneNumber = new TelephoneNumber();
    }

    [XmlElement(ElementName = "contactName")]
    public ContactName ContactName { get; set; }

    [XmlElement(ElementName = "EmailAddress")]
    public string EmailAddress { get; set; }

    [XmlElement(ElementName = "facsimileNumber")]
    public FacsimileNumber FacsimileNumber { get; set; }

    [XmlElement(ElementName = "telephoneNumber")]
    public TelephoneNumber TelephoneNumber { get; set; }
}

[XmlRoot(ElementName = "BusinessDescription")]
public class BusinessDescription
{
    public BusinessDescription()
    {
        BusinessName = new BusinessName();
        GlobalBusinessIdentifier = "";
        GlobalSupplyChainCode = "";
        PartnerBusinessIdentification = new List<PartnerBusinessIdentification>();
    }

    [XmlElement(ElementName = "businessName")]
    public BusinessName BusinessName { get; set; }

    [XmlElement(ElementName = "GlobalBusinessIdentifier")]
    public string? GlobalBusinessIdentifier { get; set; }

    [XmlElement(ElementName = "GlobalSupplyChainCode")]
    public string? GlobalSupplyChainCode { get; set; }

    [XmlElement(ElementName = "PartnerBusinessIdentification")]
    public List<PartnerBusinessIdentification> PartnerBusinessIdentification { get; set; }
}

[XmlRoot(ElementName = "PartnerDescription")]
public class PartnerDescription
{
    public PartnerDescription()
    {
        BusinessDescription = new BusinessDescription();
        GlobalPartnerClassificationCode = "";
        PhysicalLocation = "";
    }

    [XmlElement(ElementName = "BusinessDescription")]
    public BusinessDescription BusinessDescription { get; set; }

    [XmlElement(ElementName = "GlobalPartnerClassificationCode")]
    public string? GlobalPartnerClassificationCode { get; set; }

    [XmlElement(ElementName = "PhysicalLocation")]
    public string PhysicalLocation { get; set; }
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
    public string? GlobalPartnerRoleClassificationCode { get; set; }

    [XmlElement(ElementName = "PartnerDescription")]
    public PartnerDescription PartnerDescription { get; set; }
}

[XmlRoot(ElementName = "fromRole")]
public class FromRole
{
    public FromRole() => PartnerRoleDescription = new PartnerRoleDescription();

    [XmlElement(ElementName = "PartnerRoleDescription")]
    public PartnerRoleDescription PartnerRoleDescription { get; set; }
}

[XmlRoot(ElementName = "inventoryReportDateTime")]
public class InventoryReportDateTime
{
    public InventoryReportDateTime() => DateTimeStamp = "";

    [XmlElement(ElementName = "DateTimeStamp")]
    public string DateTimeStamp { get; set; }
}

[XmlRoot(ElementName = "DocumentReference")]
public class DocumentReference
{
    public DocumentReference()
    {
        DateTimeStamp = "";
        GlobalDocumentReferenceTypeCode = "";
        LineItemNumber = 0;
        ProprietaryDocumentIdentifier = "";
    }

    [XmlElement(ElementName = "DateTimeStamp")]
    public string DateTimeStamp { get; set; }

    [XmlElement(ElementName = "GlobalDocumentReferenceTypeCode")]
    public string GlobalDocumentReferenceTypeCode { get; set; }

    [XmlElement(ElementName = "LineItemNumber")]
    public int LineItemNumber { get; set; }

    [XmlElement(ElementName = "ProprietaryDocumentIdentifier")]
    public string ProprietaryDocumentIdentifier { get; set; }
}

[XmlRoot(ElementName = "PartnerBusinessIdentification")]
public class PartnerBusinessIdentification
{
    public PartnerBusinessIdentification()
    {
        ProprietaryBusinessIdentifier = "";
        ProprietaryDomainIdentifier = "";
        ProprietaryIdentifierAuthority = "";
    }

    [XmlElement(ElementName = "ProprietaryBusinessIdentifier")]
    public string ProprietaryBusinessIdentifier { get; set; }

    [XmlElement(ElementName = "ProprietaryDomainIdentifier")]
    public string? ProprietaryDomainIdentifier { get; set; }

    [XmlElement(ElementName = "ProprietaryIdentifierAuthority")]
    public string? ProprietaryIdentifierAuthority { get; set; }
}

[XmlRoot(ElementName = "inTransitFrom")]
public class InTransitFrom
{
    public InTransitFrom() =>
        PartnerDescription = new PartnerDescription();

    [XmlElement(ElementName = "PartnerDescription")]
    public PartnerDescription PartnerDescription { get; set; }
}

[XmlRoot(ElementName = "inTransitQuantity")]
public class InTransitQuantity
{
    public InTransitQuantity() => ProductQuantity = 0;

    [XmlElement(ElementName = "ProductQuantity")]
    public decimal ProductQuantity { get; set; }
}

[XmlRoot(ElementName = "inTransitTo")]
public class InTransitTo
{
    public InTransitTo() => PartnerDescription = new PartnerDescription();

    [XmlElement(ElementName = "PartnerDescription")]
    public PartnerDescription PartnerDescription { get; set; }
}

[XmlRoot(ElementName = "IntraCompanyTransfer")]
public class IntraCompanyTransfer
{
    public IntraCompanyTransfer()
    {
        InTransitFrom = new InTransitFrom();
        InTransitQuantity = new InTransitQuantity();
        InTransitTo = new InTransitTo();
    }

    [XmlElement(ElementName = "inTransitFrom")]
    public InTransitFrom InTransitFrom { get; set; }

    [XmlElement(ElementName = "inTransitQuantity")]
    public InTransitQuantity InTransitQuantity { get; set; }

    [XmlElement(ElementName = "inTransitTo")]
    public InTransitTo InTransitTo { get; set; }
}

[XmlRoot(ElementName = "inventoryLocation")]
public class InventoryLocation
{
    public InventoryLocation() => PartnerDescription = new PartnerDescription();

    [XmlElement(ElementName = "PartnerDescription")]
    public PartnerDescription PartnerDescription { get; set; }
}

[XmlRoot(ElementName = "inventoryOwner")]
public class InventoryOwner
{
    public InventoryOwner() => BusinessDescription = new BusinessDescription();

    [XmlElement(ElementName = "BusinessDescription")]
    public BusinessDescription BusinessDescription { get; set; }
}

[XmlRoot(ElementName = "SerialNumberIdentification")]
public class SerialNumberIdentification
{
    public SerialNumberIdentification() => ProprietarySerialIdentifier = "";

    [XmlElement(ElementName = "ProprietarySerialIdentifier")]
    public string ProprietarySerialIdentifier { get; set; }
}

[XmlRoot(ElementName = "InventoryItemIdentification")]
public class InventoryItemIdentification
{
    public InventoryItemIdentification()
    {
        ProprietaryLotIdentifier = "";
        SerialNumberIdentification = new SerialNumberIdentification();
    }

    [XmlElement(ElementName = "ProprietaryLotIdentifier")]
    public string ProprietaryLotIdentifier { get; set; }

    [XmlElement(ElementName = "SerialNumberIdentification")]
    public SerialNumberIdentification SerialNumberIdentification { get; set; }
}

[XmlRoot(ElementName = "InventoryProductQuantity")]
public class InventoryProductQuantity
{
    public InventoryProductQuantity()
    {
        GlobalInventoryCode = "";
        InventoryItemIdentification = new InventoryItemIdentification();
        ProductQuantity = 0;
    }

    [XmlElement(ElementName = "GlobalInventoryCode")]
    public string GlobalInventoryCode { get; set; }

    [XmlElement(ElementName = "InventoryItemIdentification")]
    public InventoryItemIdentification InventoryItemIdentification { get; set; }

    [XmlElement(ElementName = "ProductQuantity")]
    public decimal ProductQuantity { get; set; }
}

[XmlRoot(ElementName = "PartnerProductIdentification")]
public class PartnerProductIdentification
{
    public PartnerProductIdentification()
    {
        GlobalPartnerClassificationCode = "";
        ProprietaryProductIdentifier = "";
        RevisionIdentifier = new RevisionIdentifier();
    }

    [XmlElement(ElementName = "GlobalPartnerClassificationCode")]
    public string? GlobalPartnerClassificationCode { get; set; }

    [XmlElement(ElementName = "ProprietaryProductIdentifier")]
    public string ProprietaryProductIdentifier { get; set; }

    [XmlElement(ElementName = "RevisionIdentifier")]
    public RevisionIdentifier RevisionIdentifier { get; set; }
}

[XmlRoot(ElementName = "RevisionIdentifier")]
public class RevisionIdentifier
{
    public RevisionIdentifier() => FreeFormText = "";

    [XmlElement(ElementName = "FreeFormText")]
    public string FreeFormText { get; set; }
}

[XmlRoot(ElementName = "ProductIdentification")]
public class ProductIdentification
{
    public ProductIdentification() =>
        PartnerProductIdentification = new PartnerProductIdentification();

    [XmlElement(ElementName = "PartnerProductIdentification")]
    public PartnerProductIdentification PartnerProductIdentification { get; set; }
}

[XmlRoot(ElementName = "InventoryReportLineItem")]
public class InventoryReportLineItem
{
    public InventoryReportLineItem()
    {
        DocumentReference = new DocumentReference();
        GlobalProductUnitOfMeasureCode = "";
        IntraCompanyTransfer = new IntraCompanyTransfer();
        InventoryLocation = new InventoryLocation();
        InventoryOwner = new InventoryOwner();
        InventoryProductQuantity = new InventoryProductQuantity();
        ProductIdentification = new ProductIdentification();
    }

    [XmlElement(ElementName = "DocumentReference")]
    public DocumentReference DocumentReference { get; set; }

    [XmlElement(ElementName = "GlobalProductUnitOfMeasureCode")]
    public string GlobalProductUnitOfMeasureCode { get; set; }

    [XmlElement(ElementName = "IntraCompanyTransfer")]
    public IntraCompanyTransfer IntraCompanyTransfer { get; set; }

    [XmlElement(ElementName = "inventoryLocation")]
    public InventoryLocation InventoryLocation { get; set; }

    [XmlElement(ElementName = "inventoryOwner")]
    public InventoryOwner InventoryOwner { get; set; }

    [XmlElement(ElementName = "InventoryProductQuantity")]
    public InventoryProductQuantity InventoryProductQuantity { get; set; }

    [XmlElement(ElementName = "ProductIdentification")]
    public ProductIdentification ProductIdentification { get; set; }
}

[XmlRoot(ElementName = "InventoryReport")]
public class InventoryReport
{
    public InventoryReport()
    {
        InventoryReportDateTime = new InventoryReportDateTime();
        InventoryReportLineItem = new List<InventoryReportLineItem>();
    }

    [XmlElement(ElementName = "inventoryReportDateTime")]
    public InventoryReportDateTime InventoryReportDateTime { get; set; }

    [XmlElement(ElementName = "InventoryReportLineItem")]
    public List<InventoryReportLineItem> InventoryReportLineItem { get; set; }
}

[XmlRoot(ElementName = "thisDocumentGenerationDateTime")]
public class ThisDocumentGenerationDateTime
{
    public ThisDocumentGenerationDateTime() => DateTimeStamp = "";

    [XmlElement(ElementName = "DateTimeStamp")]
    public string DateTimeStamp { get; set; }
}

[XmlRoot(ElementName = "thisDocumentIdentifier")]
public class ThisDocumentIdentifier
{
    public ThisDocumentIdentifier() => ProprietaryDocumentIdentifier = "";

    [XmlElement(ElementName = "ProprietaryDocumentIdentifier")]
    public string ProprietaryDocumentIdentifier { get; set; }
}

[XmlRoot(ElementName = "toRole")]
public class ToRole
{
    public ToRole() => PartnerRoleDescription = new PartnerRoleDescription();

    [XmlElement(ElementName = "PartnerRoleDescription")]
    public PartnerRoleDescription PartnerRoleDescription { get; set; }
}