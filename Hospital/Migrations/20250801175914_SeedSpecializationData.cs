using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hospital.Migrations
{
    /// <inheritdoc />
    public partial class SeedSpecializationData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("insert into Specialization (Id, Name) values (1, 'Cardiology');insert into Specialization (Id, Name) values (2, 'Neurology');insert into Specialization (Id, Name) values (3, 'Orthopedics');insert into Specialization (Id, Name) values (4, 'Dermatology');insert into Specialization (Id, Name) values (5, 'Pediatrics');insert into Specialization (Id, Name) values (6, 'Cardiology');insert into Specialization (Id, Name) values (7, 'Neurology');insert into Specialization (Id, Name) values (8, 'Orthopedics');insert into Specialization (Id, Name) values (9, 'Dermatology');insert into Specialization (Id, Name) values (10, 'Pediatrics');insert into Specialization (Id, Name) values (11, 'Cardiology');insert into Specialization (Id, Name) values (12, 'Neurology');insert into Specialization (Id, Name) values (13, 'Orthopedics');insert into Specialization (Id, Name) values (14, 'Dermatology');insert into Specialization (Id, Name) values (15, 'Pediatrics');insert into Specialization (Id, Name) values (16, 'Cardiology');insert into Specialization (Id, Name) values (17, 'Neurology');insert into Specialization (Id, Name) values (18, 'Orthopedics');insert into Specialization (Id, Name) values (19, 'Dermatology');insert into Specialization (Id, Name) values (20, 'Pediatrics');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("TRUNCATE TABLE Specialization");
        }
    }
}
