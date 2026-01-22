namespace Weather.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddUnitsTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Units",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    Unit = c.String(nullable: false, maxLength: 50),
                    UnitType = c.String(nullable: false, maxLength: 50),
                    UnitSymbol = c.String(nullable: false, maxLength: 10),
                })
                .PrimaryKey(t => t.Id);

        }

        public override void Down()
        {
            DropTable("dbo.Units");
        }
    }
}
