namespace Weather.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class RenameDeletedWeatherToDeletedModifiedWeather : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.DeletedWeathers", newName: "DeletedModifiedWeathers");
        }

        public override void Down()
        {
            RenameTable(name: "dbo.DeletedModifiedWeathers", newName: "DeletedWeathers");
        }
    }
}
