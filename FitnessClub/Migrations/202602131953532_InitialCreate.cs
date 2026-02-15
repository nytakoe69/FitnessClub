namespace FitnessClub.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Clients",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FullName = c.String(),
                        Phone = c.String(),
                        Email = c.String(),
                        BirthDate = c.DateTime(),
                        RegistrationDate = c.DateTime(nullable: false),
                        PhotoPath = c.String(),
                        Notes = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Memberships",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ClientId = c.Int(nullable: false),
                        MembershipTypeId = c.Int(nullable: false),
                        StartDate = c.DateTime(nullable: false),
                        EndDate = c.DateTime(nullable: false),
                        StatusId = c.Int(nullable: false),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        FrozenDays = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Clients", t => t.ClientId, cascadeDelete: true)
                .ForeignKey("dbo.MembershipTypes", t => t.MembershipTypeId, cascadeDelete: true)
                .Index(t => t.ClientId)
                .Index(t => t.MembershipTypeId);
            
            CreateTable(
                "dbo.MembershipTypes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        DurationDays = c.Int(nullable: false),
                        VisitsCount = c.Int(nullable: false),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Trainers",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FullName = c.String(),
                        Specialization = c.String(),
                        Phone = c.String(),
                        Email = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Login = c.String(),
                        Password = c.String(),
                        FullName = c.String(),
                        RoleId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Visits",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ClientId = c.Int(nullable: false),
                        VisitTime = c.DateTime(nullable: false),
                        MembershipId = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Clients", t => t.ClientId, cascadeDelete: true)
                .ForeignKey("dbo.Memberships", t => t.MembershipId)
                .Index(t => t.ClientId)
                .Index(t => t.MembershipId);
            
            CreateTable(
                "dbo.WorkoutSchedules",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        WorkoutTypeId = c.Int(nullable: false),
                        TrainerId = c.Int(nullable: false),
                        StartTime = c.DateTime(nullable: false),
                        EndTime = c.DateTime(nullable: false),
                        MaxParticipants = c.Int(nullable: false),
                        RoomNumber = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Trainers", t => t.TrainerId, cascadeDelete: true)
                .ForeignKey("dbo.WorkoutTypes", t => t.WorkoutTypeId, cascadeDelete: true)
                .Index(t => t.WorkoutTypeId)
                .Index(t => t.TrainerId);
            
            CreateTable(
                "dbo.WorkoutTypes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Description = c.String(),
                        DurationMinutes = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.WorkoutSchedules", "WorkoutTypeId", "dbo.WorkoutTypes");
            DropForeignKey("dbo.WorkoutSchedules", "TrainerId", "dbo.Trainers");
            DropForeignKey("dbo.Visits", "MembershipId", "dbo.Memberships");
            DropForeignKey("dbo.Visits", "ClientId", "dbo.Clients");
            DropForeignKey("dbo.Memberships", "MembershipTypeId", "dbo.MembershipTypes");
            DropForeignKey("dbo.Memberships", "ClientId", "dbo.Clients");
            DropIndex("dbo.WorkoutSchedules", new[] { "TrainerId" });
            DropIndex("dbo.WorkoutSchedules", new[] { "WorkoutTypeId" });
            DropIndex("dbo.Visits", new[] { "MembershipId" });
            DropIndex("dbo.Visits", new[] { "ClientId" });
            DropIndex("dbo.Memberships", new[] { "MembershipTypeId" });
            DropIndex("dbo.Memberships", new[] { "ClientId" });
            DropTable("dbo.WorkoutTypes");
            DropTable("dbo.WorkoutSchedules");
            DropTable("dbo.Visits");
            DropTable("dbo.Users");
            DropTable("dbo.Trainers");
            DropTable("dbo.MembershipTypes");
            DropTable("dbo.Memberships");
            DropTable("dbo.Clients");
        }
    }
}
