namespace Weather.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class CreateWeatherTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Weathers",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    Code = c.String(),
                    Description = c.String(),
                    TemperatureLow = c.Decimal(nullable: false, precision: 18, scale: 2),
                    TemperatureHigh = c.Decimal(nullable: false, precision: 18, scale: 2),
                    TemperatureNormal = c.Decimal(nullable: false, precision: 18, scale: 2),
                    TemperatureRequired = c.Decimal(nullable: false, precision: 18, scale: 2),
                    PressureLow = c.Decimal(nullable: false, precision: 18, scale: 2),
                    PressureHigh = c.Decimal(nullable: false, precision: 18, scale: 2),
                    PressureNormal = c.Decimal(nullable: false, precision: 18, scale: 2),
                    PressureRequired = c.Decimal(nullable: false, precision: 18, scale: 2),
                    CreatedBy = c.String(),
                    CreatedDate = c.DateTime(nullable: false),
                    ModifiedBy = c.String(),
                    ModifiedDate = c.DateTime(),
                })
                .PrimaryKey(t => t.Id);

        }

        public override void Down()
        {
            DropTable("dbo.Weathers");
        }
    }
}
