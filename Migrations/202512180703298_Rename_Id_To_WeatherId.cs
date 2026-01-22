namespace Weather.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Rename_Id_To_WeatherId : DbMigration
    {
        public override void Up()
        {
            RenameColumn(
                table: "dbo.WeatherEntities",
                name: "Id",
                newName: "WeatherId"
            );


            RenameColumn(
                table: "dbo.DeletedModifiedWeathers",
                name: "Id",
                newName: "WeatherId"
            );
        }

        public override void Down()
        {
            RenameColumn(
                table: "dbo.WeatherEntities",
                name: "WeatherId",
                newName: "Id"
            );

            RenameColumn(
                table: "dbo.DeletedModifiedWeathers",
                name: "WeatherId",
                newName: "Id"
            );
        }
    }
}
