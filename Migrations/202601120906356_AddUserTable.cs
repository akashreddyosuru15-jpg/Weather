namespace Weather.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddUserTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Users",
                c => new
                {
                    UserId = c.Int(nullable: false, identity: true),
                    LoginId = c.String(nullable: false, maxLength: 50),
                    Password = c.String(nullable: false, maxLength: 200),
                    CreatedBy = c.String(maxLength: 50),
                    CreatedDate = c.DateTime(nullable: false),
                    ModifiedBy = c.String(maxLength: 50),
                    ModifiedDate = c.DateTime(),
                    DeletedBy = c.String(maxLength: 50),
                    DeletedDate = c.DateTime(),
                })
                .PrimaryKey(t => t.UserId)
                .Index(t => t.LoginId, unique: true);

        }

        public override void Down()
        {
            DropIndex("dbo.Users", new[] { "LoginId" });
            DropTable("dbo.Users");
        }
    }
}
