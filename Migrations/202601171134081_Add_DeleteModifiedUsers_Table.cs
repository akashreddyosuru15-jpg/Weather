namespace Weather.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Add_DeleteModifiedUsers_Table : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.DeleteModifiedUsers",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    LoginId = c.String(),
                    UserName = c.String(),
                    Password = c.String(),
                    ContactNumber = c.String(),
                    Email = c.String(),
                    ModifiedBy = c.String(),
                    ModifiedDate = c.DateTime(),
                    DeletedBy = c.String(),
                    DeletedDate = c.DateTime(),
                })
                .PrimaryKey(t => t.Id);

        }

        public override void Down()
        {
            DropTable("dbo.DeleteModifiedUsers");
        }
    }
}
