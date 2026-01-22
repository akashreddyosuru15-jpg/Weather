namespace Weather.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class MakeDeletedDateNullable : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.DeletedWeathers", "DeletedDate", c => c.DateTime());
            AlterColumn("dbo.Weathers", "DeletedDate", c => c.DateTime());
        }

        public override void Down()
        {
            AlterColumn("dbo.Weathers", "DeletedDate", c => c.DateTime(nullable: false));
            AlterColumn("dbo.DeletedWeathers", "DeletedDate", c => c.DateTime(nullable: false));
        }
    }
}
