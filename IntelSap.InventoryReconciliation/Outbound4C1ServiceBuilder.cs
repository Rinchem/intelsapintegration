using ChemStarEmailHelper;
using ChemStarWmsDataHelper;
using ChemStarWmsDataHelper.Models;
using IntelSap.Common;
using IntelSap.Common.Outbound;
using IntelSap.Common.Outbound.Sender;
using IntelSap.InventoryReconciliation._4C1;
using IntelSap.InventoryReconciliation.DataAccessor;
using Microsoft.EntityFrameworkCore;
using nsoftware.IPWorksEDI;

namespace IntelSap.InventoryReconciliation;

internal class Outbound4C1ServiceBuilder
{
    private static readonly DbContextOptionsBuilder<WmsDbContext> WmsOptionsBuilder =
        new DbContextOptionsBuilder<WmsDbContext>().UseSqlServer(Configuration.WmsConnectionString);

    private static readonly DbContextOptionsBuilder ActivityBoardOptionsBuilder =
        new DbContextOptionsBuilder().UseSqlite(Configuration.ActivityBoardConnectionString);

    /* TODO - Suggestion - 
     * While a simple method, I think the structure/format of this method looks a bit unclear/cluttered.
     * I think the "vertical" writing of code has its place and benefits, 
     * like in the case of the OutboundPipService object creation on line 34. 
     * That constructor alone is kind of a complex/loaded object being created
     * so it kind of makes sense to new line each argument so you can see the list of arguments needed.
     * 
     * However with the Build method there's only a single argument, and by spacing it out like this we turn 1 line into 4
     * and think we gain very little in readability vs. if it were all just on a single line. 
     * I know you like keeping things within a horiz char limit(100 I think you said which 
     * this tech breaks by a few chars) and I do think you can have too much on one line,
     * but in this case I think it suffers a bit from being expanded out like so.
     * 
     * Furthering my thought on this is the parenthesis had to be manually set for indentation, which to me anything
     * being manually indented is another sign that the code might have strayed too far from "well formatted".
     */
    public static OutboundPipService<WmsInventoryV1, Rnifsender> Build
    (
        IEmailController emailController
    )
    {
        var activityBoard = ActivityBoard.MigrateActivityBoard(ActivityBoardOptionsBuilder.Options);
        return new OutboundPipService<WmsInventoryV1, Rnifsender>(
            "Inventory Reconciliation (4C1)",
            new WmsInventoryAccessor(new WmsDbContext(WmsOptionsBuilder.Options)),
            emailController,
            new InventorySnapshotConverter(),
            new PipSender(Configuration.RosettaNetOptions, activityBoard.ActivityBoardController),
            activityBoard);
    }
}