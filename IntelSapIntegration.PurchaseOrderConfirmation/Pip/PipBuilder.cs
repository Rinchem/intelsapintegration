using System.Globalization;
using ChemStarWmsDataHelper.Models;
using IntelSapIntegration.PurchaseOrderConfirmation.Pip.Models._4B2;
using Serilog;

namespace IntelSapIntegration.PurchaseOrderConfirmation.Pip;

public class PipBuilder
{
    private readonly WmsOrderV1 _order;
    private readonly ShipmentReceiptNotification _shipmentNotification;

    public PipBuilder(WmsOrderV1 order)
    {
        _order = order;
        _shipmentNotification = new ShipmentReceiptNotification();
    }

    public ShipmentReceiptNotification Build()
    {
        Log.Debug("Building PIP header info.");
        ConfigureHeaderInfo();
        Log.Debug("Building PIP line item info.");
        ConfigureLineItems();
        Log.Debug("Building PIP footer info.");
        ConfigureFooterInfo();

        return _shipmentNotification;
    }

    /// <summary>
    /// Header Info.
    /// </summary>
    private void ConfigureHeaderInfo()
    {
        // Contact Info
        var fromRoleCriteria = _shipmentNotification.FromRole.PartnerRoleDescription;
        fromRoleCriteria.ContactInformation.ContactName.FreeFormText = "TE Contact Name";
        fromRoleCriteria.ContactInformation.EmailAddress = "TE Contact Email";
        fromRoleCriteria.ContactInformation.EmailAddress = "TE Telephone Number";
        fromRoleCriteria.GlobalPartnerRoleClassificationCode = "Consignee";

        // BusinessDescription
        var fromRoleBusinessCriteria = fromRoleCriteria.PartnerDescription;
        fromRoleBusinessCriteria.BusinessDescription.GlobalBusinessIdentifier = 123; // TE DUNS # TODO
        fromRoleBusinessCriteria.BusinessDescription.GlobalSupplyChainCode = "Electronic Components";
        fromRoleBusinessCriteria.GlobalPartnerClassificationCode = "Distributor";

        _shipmentNotification.GlobalDocumentFunctionCode = "Request";

        var srirCriteria = _shipmentNotification.ShipmentReceiptInformationResource;
        srirCriteria.ContainerTotalCount.CountableAmount = 1;
        srirCriteria.FreightReference.ProprietaryDocumentIdentifier = Convert.ToDouble(_order.PurchaseOrderNumber);
        srirCriteria.ReceiptDate.DateTimeStamp = _order.ActualDeliverDate.ToString(); //TODO is this 'received date'?

        // Received By.
        var receivedBy = srirCriteria.ReceivedBy.PartnerDescription;
        receivedBy.BusinessDescription.GlobalBusinessIdentifier = 123; // 3PL Corporate DUNS # TODO
        receivedBy.GlobalPartnerClassificationCode = "Distributor";

        // Physical Location.
        var physicalLocation = receivedBy.PhysicalLocation;
        physicalLocation.GlobalLocationIdentifier = 123 + _order.ShipToWarehouseCode; //TODO 3PL Corp Duns# + Alias Tables on ShipToWarehouseCode.

        // Received By PartnerLocation 1
        var partnerIdentification1 = new PartnerLocationIdentification
        {
            ProprietaryDomainIdentifier = "Plant",
            ProprietaryIdentifierAuthority = "Intel",
            ProprietaryLocationIdentifier = 123 + _order.ShipToWarehouseCode //TODO ReceivingPlantCode + Alias Table on ShipToWarehouseCode.
        };

        // Received By PartnerLocation 2
        var partnerIdentification2 = new PartnerLocationIdentification
        {
            ProprietaryDomainIdentifier = "Storage Location",
            ProprietaryIdentifierAuthority = "Intel",
            ProprietaryLocationIdentifier = "TBD"
        };
        // Add entries.
        physicalLocation.PartnerLocationIdentification.Add(partnerIdentification1);
        physicalLocation.PartnerLocationIdentification.Add(partnerIdentification2);

        // Received From
        var receivedFrom = srirCriteria.ReceivedFrom;
        receivedFrom.PartnerDescription.BusinessDescription.BusinessName.FreeFormText = 123; //Convert.ToInt32(_order.SupplierCode); //TODO ALIAS table

        // TODO PhysicalAddress Line81 on Excel is missing whole section on object?
        // _shipmentNotification.ShipmentReceiptInformationResource.ReceivedFrom.PartnerDescription.PhysicalLocation

        // Shipment Id
        srirCriteria.ShipmentIdentifier.ProprietaryReferenceIdentifier = "TBD"; //TODO TBD
    }

    /// <summary>
    /// Here you will create a new ShipmentReceiptLineItem, and then add
    /// it to the ShipmentReceiptInformationResource.ShipmentReceiptNotificationLineItem List.
    /// </summary>
    private void ConfigureLineItems()
    {
        foreach (var lineItem in _order.Lines)
        {
            ShipmentReceiptNotificationLineItem newLineItem = new();
            newLineItem.DocumentSubLineReference.GlobalDocumentReferenceTypeCode = "Purchase Order";
            newLineItem.DocumentSubLineReference.LineNumber = 1; //TODO Pull From ClientOnly DB.
            newLineItem.DocumentSubLineReference.ProprietaryDocumentIdentifier = 1; // TODO Pull From ClientOnly DB.

            newLineItem.GlobalProductUnitOfMeasureCode = lineItem.UnitOfMeasure;

            // newLineItem.LotReference.ExpiryDate.DateStamp = lineItem.ExpirationDate; //TODO Needs property added.
            newLineItem.LotReference.ReceivedLot.ProprietaryLotIdentifier = lineItem.Lot; // TODO Highlighted in red.
            newLineItem.LotReference.ReceivedLotQuantity.ProductQuantity = Convert.ToInt32(lineItem.CompletedQuantity); // TODO is this Trans.Qty?

            newLineItem.ManufacturerProfile.CountryOfOrigin.GlobalCountryCode = "TBD"; //TODO TBD
            // newLineItem.ManufacturerProfile.ManufactureDate.DateStamp = lineItem.ManufacturerDate; //TODO Needs property added.
            // newLineItem.ManufacturerProfile.ReceivedProductSerialNumber.ProprietarySerialIdentifier = "stuff" //TODO PIP missing field.

            newLineItem.ProductIdentification.PartnerProductIdentification.GlobalPartnerClassificationCode = "End User";
            newLineItem.ProductIdentification.PartnerProductIdentification.ProprietaryProductIdentifier = lineItem.EndUserPartNumber; //TODO might be null
            newLineItem.ProductIdentification.PartnerProductIdentification.RevisionIdentifier.FreeFormText = "ConsignmentOrProject"; //TODO Either Or. Not sure yet.

            // Quantity Info.
            // newLineItem.QuantityInformation.AcceptedQuantity = //TODO Rollup Transaction Qty.
            // newLineItem.QuantityInformation.ReceivedQuantity = //TODO Dunno

            // Add entry to list.
            _shipmentNotification.ShipmentReceiptInformationResource.ShipmentReceiptNotificationLineItem.Add(newLineItem);
        }
    }

    private void ConfigureFooterInfo()
    {
        // Footer info.
        var srirCriteria = _shipmentNotification.ShipmentReceiptInformationResource;
        srirCriteria.ShipmentReceiptReportDateTime.DateTimeStamp = DateTime.Now.ToString(CultureInfo.InvariantCulture); //TODO needs formatting.

        // Tracking references.
        // srirCriteria.TrackingReference[0].GlobalTrackingReferenceTypeCode = "TBD" // TODO TBD
        // srirCriteria.TrackingReference[0].ProprietaryShipmentTrackingIdentifier = "TBD" // TODO TBD

        // Transported By PartnerBusinessId 1
        var partnerBusinessId1 = new PartnerBusinessIdentification
        {
            ProprietaryBusinessIdentifier = _order.CarrierService, //TODO ALIAS table
            ProprietaryDomainIdentifier = "SCAC"
        };

        // Transported By PartnerBusinessId 2
        var partnerBusinessId2 = new PartnerBusinessIdentification
        {
            ProprietaryBusinessIdentifier = "Service Level",
            ProprietaryDomainIdentifier = "Service Level"
        };
        // Add entries to receipt.
        srirCriteria.TransportedBy.PartnerCompanyDescription.BusinessDescription.PartnerBusinessIdentification.Add(partnerBusinessId1);
        srirCriteria.TransportedBy.PartnerCompanyDescription.BusinessDescription.PartnerBusinessIdentification.Add(partnerBusinessId2);

        // Transported By Global Id Code.
        srirCriteria.TransportedBy.PartnerCompanyDescription.GlobalPartnerClassificationCode = "Carrier";

        // This Document Info.
        _shipmentNotification.ThisDocumentGenerationDateTime.DateTimeStamp = DateTime.Now.ToString(); //TODO needs formatting.
        _shipmentNotification.ThisDocumentIdentifier.ProprietaryDocumentIdentifier = _order.PurchaseOrderNumber;

        // To Role Contact Info.
        var toRole = _shipmentNotification.ToRole.PartnerRoleDescription;
        toRole.ContactInformation.EmailAddress = "Intel Email Address";
        toRole.ContactInformation.TelephoneNumber.CommunicationsNumber = 123; // Todo Intel Phone #

        toRole.GlobalPartnerRoleClassificationCode = "Shipment Information User";
        toRole.PartnerDescription.BusinessDescription.GlobalBusinessIdentifier = 123; // TODO Intel DUNS #
        toRole.PartnerDescription.BusinessDescription.GlobalSupplyChainCode = "Electronic Components";
        toRole.PartnerDescription.GlobalPartnerClassificationCode = "Manufacturer";
    }
}