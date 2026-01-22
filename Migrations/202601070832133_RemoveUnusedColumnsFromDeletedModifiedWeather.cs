namespace Weather.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class RemoveUnusedColumnsFromDeletedModifiedWeather : DbMigration
    {
        public override void Up()
        {
            CreateTable(
               "dbo.DeletedModifiedUnits",
               c => new
               {
                   DeletedId = c.Int(nullable: false, identity: true),
                   UnitId = c.Int(nullable: false),
                   Unit = c.String(),
                   UnitType = c.String(),
                   UnitSymbol = c.String(),
                   CreatedBy = c.String(),
                   CreatedDate = c.DateTime(nullable: false),
                   ModifiedBy = c.String(),
                   ModifiedDate = c.DateTime(),
                   DeletedBy = c.String(),
                   DeletedDate = c.DateTime(nullable: false),
               })
               .PrimaryKey(t => t.DeletedId);


            RenameColumn("dbo.Units", "Id", "UnitId");


            Sql("UPDATE dbo.DeletedModifiedWeathers SET DeletedDate = GETDATE() WHERE DeletedDate IS NULL");


            AlterColumn("dbo.DeletedModifiedWeathers", "DeletedDate", c => c.DateTime(nullable: false));


            DropPrimaryKey("dbo.Units");
            AddPrimaryKey("dbo.Units", "UnitId");
        }

        public override void Down()
        {
            DropPrimaryKey("dbo.Units");
            RenameColumn("dbo.Units", "UnitId", "Id");
            AddPrimaryKey("dbo.Units", "Id");
            AlterColumn("dbo.DeletedModifiedWeathers", "DeletedDate", c => c.DateTime());
            DropTable("dbo.DeletedModifiedUnits");
        }
    }
}

