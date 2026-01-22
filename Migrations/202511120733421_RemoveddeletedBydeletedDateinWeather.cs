namespace Weather.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class RemoveddeletedBydeletedDateinWeather : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Weathers", "DeletedBy");
            DropColumn("dbo.Weathers", "DeletedDate");
        }

        public override void Down()
        {
            AddColumn("dbo.Weathers", "DeletedDate", c => c.DateTime());
            AddColumn("dbo.Weathers", "DeletedBy", c => c.String());
        }
    }
}
