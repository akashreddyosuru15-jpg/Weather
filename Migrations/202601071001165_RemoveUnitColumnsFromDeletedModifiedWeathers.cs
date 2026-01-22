namespace Weather.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class RemoveUnitColumnsFromDeletedModifiedWeathers : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.DeletedModifiedWeathers", "UnitId");
            DropColumn("dbo.DeletedModifiedWeathers", "Unit");
            DropColumn("dbo.DeletedModifiedWeathers", "UnitType");
            DropColumn("dbo.DeletedModifiedWeathers", "UnitSymbol");
        }

        public override void Down()
        {
            AddColumn("dbo.DeletedModifiedWeathers", "UnitSymbol", c => c.String());
            AddColumn("dbo.DeletedModifiedWeathers", "UnitType", c => c.String());
            AddColumn("dbo.DeletedModifiedWeathers", "Unit", c => c.String());
            AddColumn("dbo.DeletedModifiedWeathers", "UnitId", c => c.Int());
        }
    }
}
