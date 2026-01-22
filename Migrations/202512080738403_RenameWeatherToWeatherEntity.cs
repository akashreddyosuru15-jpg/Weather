namespace Weather.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class RenameWeatherToWeatherEntity : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Weathers", newName: "WeatherEntities");
        }

        public override void Down()
        {
            RenameTable(name: "dbo.WeatherEntities", newName: "Weathers");
        }
    }
}
