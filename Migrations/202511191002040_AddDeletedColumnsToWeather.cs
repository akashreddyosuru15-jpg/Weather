namespace Weather.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddDeletedColumnsToWeather : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Weathers", "DeletedBy", c => c.String());
            AddColumn("dbo.Weathers", "DeletedDate", c => c.DateTime());
        }

        public override void Down()
        {
            DropColumn("dbo.Weathers", "DeletedDate");
            DropColumn("dbo.Weathers", "DeletedBy");
        }
    }
}
