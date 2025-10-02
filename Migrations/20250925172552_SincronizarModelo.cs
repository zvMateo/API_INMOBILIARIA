using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Inmobiliaria_API.Migrations
{
    /// <inheritdoc />
    public partial class SincronizarModelo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Agentquestionsoperationproperties",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Typeid = table.Column<int>(type: "integer", nullable: false),
                    Questions = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Agentquestionsoperationproperties", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Agentquestionstypeproperties",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Typeid = table.Column<int>(type: "integer", nullable: false),
                    Questions = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Agentquestionstypeproperties", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Asociados",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Identificador = table.Column<string>(type: "text", nullable: false),
                    RazonSocial = table.Column<string>(type: "text", nullable: false),
                    Domicilio = table.Column<string>(type: "text", nullable: true),
                    Telefono = table.Column<string>(type: "text", nullable: true),
                    Email = table.Column<string>(type: "text", nullable: true),
                    Saldo = table.Column<decimal>(type: "numeric", nullable: true),
                    FechaVencimientoSaldo = table.Column<DateOnly>(type: "date", nullable: true),
                    Estado = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Asociados", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ChatSessions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SessionId = table.Column<string>(type: "text", nullable: false),
                    Platform = table.Column<string>(type: "text", nullable: false),
                    CurrentStep = table.Column<string>(type: "text", nullable: true),
                    UsuarioDni = table.Column<string>(type: "text", nullable: true),
                    AsociadoId = table.Column<int>(type: "integer", nullable: true),
                    UsuarioNombre = table.Column<string>(type: "text", nullable: true),
                    UsuarioDomicilio = table.Column<string>(type: "text", nullable: true),
                    UsuarioTelefono = table.Column<string>(type: "text", nullable: true),
                    UsuarioEmail = table.Column<string>(type: "text", nullable: true),
                    ServiciosDisponibles = table.Column<string>(type: "text", nullable: true),
                    ServicioSeleccionado = table.Column<string>(type: "text", nullable: true),
                    ServicioId = table.Column<int>(type: "integer", nullable: true),
                    EmpresaId = table.Column<int>(type: "integer", nullable: true),
                    MotivosDisponibles = table.Column<string>(type: "text", nullable: true),
                    MotivoSeleccionado = table.Column<string>(type: "text", nullable: true),
                    MotivoId = table.Column<int>(type: "integer", nullable: true),
                    DomicilioProblema = table.Column<string>(type: "text", nullable: true),
                    DescripcionProblema = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatSessions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClientesUrbacors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NroCliente = table.Column<string>(type: "text", nullable: false),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: true),
                    Dni = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClientesUrbacors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContactShips",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CallId = table.Column<string>(type: "text", nullable: true),
                    AgentId = table.Column<string>(type: "text", nullable: true),
                    ContactData = table.Column<string>(type: "text", nullable: true),
                    CurrentDayTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CallStatus = table.Column<string>(type: "text", nullable: true),
                    CallType = table.Column<string>(type: "text", nullable: true),
                    FromNumber = table.Column<string>(type: "text", nullable: true),
                    ToNumber = table.Column<string>(type: "text", nullable: true),
                    ToolName = table.Column<string>(type: "text", nullable: true),
                    Args = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactShips", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "currenciesai",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    active = table.Column<bool>(type: "boolean", nullable: true, defaultValue: true),
                    symbol = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("currenciesai_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Documents",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Content = table.Column<string>(type: "text", nullable: true),
                    Metadata = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Empresas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RazonSocial = table.Column<string>(type: "text", nullable: false),
                    NombreFantasia = table.Column<string>(type: "text", nullable: true),
                    Cuit = table.Column<string>(type: "text", nullable: false),
                    Estado = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Empresas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Images",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Createdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Url = table.Column<string>(type: "text", nullable: false),
                    Sessionid = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Images", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "operationspropertiesai",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    active = table.Column<bool>(type: "boolean", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("operationspropertiesai_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "provincesai",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    active = table.Column<bool>(type: "boolean", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("provincesai_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ReclamosCategoriasMunicipalidads",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReclamosCategoriasMunicipalidads", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReclamosTipoUrbacors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReclamosTipoUrbacors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "typespropertiesai",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    active = table.Column<bool>(type: "boolean", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("typespropertiesai_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Canales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdEmpresa = table.Column<int>(type: "integer", nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: true),
                    IdEmpresaNavigationId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Canales", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Canales_Empresas_IdEmpresaNavigationId",
                        column: x => x.IdEmpresaNavigationId,
                        principalTable: "Empresas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Estados",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdEmpresa = table.Column<int>(type: "integer", nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: true),
                    IdEmpresaNavigationId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estados", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Estados_Empresas_IdEmpresaNavigationId",
                        column: x => x.IdEmpresaNavigationId,
                        principalTable: "Empresas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Servicios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdEmpresa = table.Column<int>(type: "integer", nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: false),
                    Icono = table.Column<string>(type: "text", nullable: true),
                    IdEmpresaNavigationId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Servicios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Servicios_Empresas_IdEmpresaNavigationId",
                        column: x => x.IdEmpresaNavigationId,
                        principalTable: "Empresas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "localitiesai",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    active = table.Column<bool>(type: "boolean", nullable: true, defaultValue: true),
                    provinceid = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("localitiesai_pkey", x => x.id);
                    table.ForeignKey(
                        name: "fk_localitiesai_provinceid",
                        column: x => x.provinceid,
                        principalTable: "provincesai",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReclamosSubCategoriasMunicipalidads",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdCategoria = table.Column<int>(type: "integer", nullable: false),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IdCategoriaNavigationId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReclamosSubCategoriasMunicipalidads", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReclamosSubCategoriasMunicipalidads_ReclamosCategoriasMunic~",
                        column: x => x.IdCategoriaNavigationId,
                        principalTable: "ReclamosCategoriasMunicipalidads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReclamosUrbacors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Direccion = table.Column<string>(type: "text", nullable: false),
                    Barrio = table.Column<string>(type: "text", nullable: true),
                    Descripcion = table.Column<string>(type: "text", nullable: false),
                    Latitud = table.Column<decimal>(type: "numeric", nullable: true),
                    Longitud = table.Column<decimal>(type: "numeric", nullable: true),
                    Foto = table.Column<string>(type: "text", nullable: true),
                    IdEstado = table.Column<int>(type: "integer", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FechaFin = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IdTipoReclamo = table.Column<int>(type: "integer", nullable: false),
                    IdCliente = table.Column<int>(type: "integer", nullable: true),
                    UrlAudio = table.Column<string>(type: "text", nullable: true),
                    DescripcionImagen = table.Column<string>(type: "text", nullable: true),
                    IdClienteNavigationId = table.Column<int>(type: "integer", nullable: true),
                    IdTipoReclamoNavigationId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReclamosUrbacors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReclamosUrbacors_ClientesUrbacors_IdClienteNavigationId",
                        column: x => x.IdClienteNavigationId,
                        principalTable: "ClientesUrbacors",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReclamosUrbacors_ReclamosTipoUrbacors_IdTipoReclamoNavigati~",
                        column: x => x.IdTipoReclamoNavigationId,
                        principalTable: "ReclamosTipoUrbacors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Colaboradores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdEmpresa = table.Column<int>(type: "integer", nullable: false),
                    IdServicio = table.Column<int>(type: "integer", nullable: false),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: true),
                    IdEmpresaNavigationId = table.Column<int>(type: "integer", nullable: false),
                    IdServicioNavigationId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Colaboradores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Colaboradores_Empresas_IdEmpresaNavigationId",
                        column: x => x.IdEmpresaNavigationId,
                        principalTable: "Empresas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Colaboradores_Servicios_IdServicioNavigationId",
                        column: x => x.IdServicioNavigationId,
                        principalTable: "Servicios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ConsultasMotivos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdEmpresa = table.Column<int>(type: "integer", nullable: false),
                    IdServicio = table.Column<int>(type: "integer", nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: false),
                    MensajeComplementario = table.Column<string>(type: "text", nullable: true),
                    IdEmpresaNavigationId = table.Column<int>(type: "integer", nullable: false),
                    IdServicioNavigationId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsultasMotivos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConsultasMotivos_Empresas_IdEmpresaNavigationId",
                        column: x => x.IdEmpresaNavigationId,
                        principalTable: "Empresas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConsultasMotivos_Servicios_IdServicioNavigationId",
                        column: x => x.IdServicioNavigationId,
                        principalTable: "Servicios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ResolucionesTipos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdEmpresa = table.Column<int>(type: "integer", nullable: false),
                    IdServicio = table.Column<int>(type: "integer", nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: true),
                    IdEmpresaNavigationId = table.Column<int>(type: "integer", nullable: false),
                    IdServicioNavigationId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResolucionesTipos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ResolucionesTipos_Empresas_IdEmpresaNavigationId",
                        column: x => x.IdEmpresaNavigationId,
                        principalTable: "Empresas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ResolucionesTipos_Servicios_IdServicioNavigationId",
                        column: x => x.IdServicioNavigationId,
                        principalTable: "Servicios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ServiciosAsociados",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdEmpresa = table.Column<int>(type: "integer", nullable: false),
                    IdServicio = table.Column<int>(type: "integer", nullable: false),
                    IdAsociado = table.Column<int>(type: "integer", nullable: false),
                    IdAsociadoNavigationId = table.Column<int>(type: "integer", nullable: false),
                    IdEmpresaNavigationId = table.Column<int>(type: "integer", nullable: false),
                    IdServicioNavigationId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiciosAsociados", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiciosAsociados_Asociados_IdAsociadoNavigationId",
                        column: x => x.IdAsociadoNavigationId,
                        principalTable: "Asociados",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ServiciosAsociados_Empresas_IdEmpresaNavigationId",
                        column: x => x.IdEmpresaNavigationId,
                        principalTable: "Empresas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ServiciosAsociados_Servicios_IdServicioNavigationId",
                        column: x => x.IdServicioNavigationId,
                        principalTable: "Servicios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "zonesai",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    active = table.Column<bool>(type: "boolean", nullable: true, defaultValue: true),
                    localityid = table.Column<long>(type: "bigint", nullable: true),
                    provinceid = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("zonesai_pkey", x => x.id);
                    table.ForeignKey(
                        name: "FK_zonesai_localitiesai_localityid",
                        column: x => x.localityid,
                        principalTable: "localitiesai",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "ReclamosSubCategoriasDetalleMunicipalidads",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdCategoria = table.Column<int>(type: "integer", nullable: false),
                    IdSubCategoria = table.Column<int>(type: "integer", nullable: false),
                    IdSubCategoriaDetalle = table.Column<int>(type: "integer", nullable: true),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IdCategoriaNavigationId = table.Column<int>(type: "integer", nullable: false),
                    IdSubCategoriaNavigationId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReclamosSubCategoriasDetalleMunicipalidads", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReclamosSubCategoriasDetalleMunicipalidads_ReclamosCategori~",
                        column: x => x.IdCategoriaNavigationId,
                        principalTable: "ReclamosCategoriasMunicipalidads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReclamosSubCategoriasDetalleMunicipalidads_ReclamosSubCateg~",
                        column: x => x.IdSubCategoriaNavigationId,
                        principalTable: "ReclamosSubCategoriasMunicipalidads",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reclamos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    IdEmpresa = table.Column<int>(type: "integer", nullable: false),
                    IdAsociado = table.Column<int>(type: "integer", nullable: false),
                    IdServicio = table.Column<int>(type: "integer", nullable: false),
                    IdConsultaMotivo = table.Column<int>(type: "integer", nullable: true),
                    IdColaborador = table.Column<int>(type: "integer", nullable: true),
                    FechaHoraCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Domicilio = table.Column<string>(type: "text", nullable: true),
                    IdEstado = table.Column<int>(type: "integer", nullable: true),
                    IdCanal = table.Column<int>(type: "integer", nullable: true),
                    FechaResolucion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Descripcion = table.Column<string>(type: "text", nullable: true),
                    ImagenUrl = table.Column<string>(type: "text", nullable: true),
                    IdAsociadoNavigationId = table.Column<int>(type: "integer", nullable: false),
                    IdCanalNavigationId = table.Column<int>(type: "integer", nullable: true),
                    IdColaboradorNavigationId = table.Column<int>(type: "integer", nullable: true),
                    IdConsultaMotivoNavigationId = table.Column<int>(type: "integer", nullable: true),
                    IdEmpresaNavigationId = table.Column<int>(type: "integer", nullable: false),
                    IdEstadoNavigationId = table.Column<int>(type: "integer", nullable: true),
                    IdServicioNavigationId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reclamos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reclamos_Asociados_IdAsociadoNavigationId",
                        column: x => x.IdAsociadoNavigationId,
                        principalTable: "Asociados",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reclamos_Canales_IdCanalNavigationId",
                        column: x => x.IdCanalNavigationId,
                        principalTable: "Canales",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Reclamos_Colaboradores_IdColaboradorNavigationId",
                        column: x => x.IdColaboradorNavigationId,
                        principalTable: "Colaboradores",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Reclamos_ConsultasMotivos_IdConsultaMotivoNavigationId",
                        column: x => x.IdConsultaMotivoNavigationId,
                        principalTable: "ConsultasMotivos",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Reclamos_Empresas_IdEmpresaNavigationId",
                        column: x => x.IdEmpresaNavigationId,
                        principalTable: "Empresas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reclamos_Estados_IdEstadoNavigationId",
                        column: x => x.IdEstadoNavigationId,
                        principalTable: "Estados",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Reclamos_Servicios_IdServicioNavigationId",
                        column: x => x.IdServicioNavigationId,
                        principalTable: "Servicios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "propertiesai",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    detail = table.Column<string>(type: "text", nullable: true),
                    active = table.Column<bool>(type: "boolean", nullable: true, defaultValue: true),
                    typepropertyid = table.Column<int>(type: "integer", nullable: true),
                    operationpropertyid = table.Column<int>(type: "integer", nullable: true),
                    zoneid = table.Column<int>(type: "integer", nullable: true),
                    currencyid = table.Column<int>(type: "integer", nullable: true),
                    address = table.Column<string>(type: "text", nullable: true),
                    lat = table.Column<string>(type: "text", nullable: true),
                    lng = table.Column<string>(type: "text", nullable: true),
                    price = table.Column<decimal>(type: "numeric", nullable: true),
                    room = table.Column<int>(type: "integer", nullable: true),
                    size = table.Column<decimal>(type: "numeric", nullable: true),
                    furnished = table.Column<bool>(type: "boolean", nullable: true),
                    pet = table.Column<bool>(type: "boolean", nullable: true),
                    parking = table.Column<bool>(type: "boolean", nullable: true),
                    terrace = table.Column<bool>(type: "boolean", nullable: true),
                    whatsapp = table.Column<string>(type: "text", nullable: true),
                    email = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("propertiesai_pkey", x => x.id);
                    table.ForeignKey(
                        name: "fk_propertiesai_currencyid",
                        column: x => x.currencyid,
                        principalTable: "currenciesai",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_propertiesai_operationpropertyid",
                        column: x => x.operationpropertyid,
                        principalTable: "operationspropertiesai",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_propertiesai_typepropertyid",
                        column: x => x.typepropertyid,
                        principalTable: "typespropertiesai",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_propertiesai_zoneid",
                        column: x => x.zoneid,
                        principalTable: "zonesai",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "ReclamosMunicipalidads",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RazonSocial = table.Column<string>(type: "text", nullable: false),
                    Dni = table.Column<string>(type: "text", nullable: false),
                    Direccion = table.Column<string>(type: "text", nullable: false),
                    Telefono = table.Column<string>(type: "text", nullable: true),
                    Imagen = table.Column<string>(type: "text", nullable: true),
                    Ubicacion = table.Column<string>(type: "text", nullable: true),
                    IdCategoria = table.Column<int>(type: "integer", nullable: true),
                    IdSubCategoria = table.Column<int>(type: "integer", nullable: true),
                    IdSubCategoriaDetalle = table.Column<int>(type: "integer", nullable: true),
                    Descripcion = table.Column<string>(type: "text", nullable: true),
                    Estado = table.Column<string>(type: "text", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FechaActualizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FechaResolucion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DescripcionResolucion = table.Column<string>(type: "text", nullable: true),
                    IdAccountChatwoot = table.Column<int>(type: "integer", nullable: true),
                    ConversationIdChatwoot = table.Column<int>(type: "integer", nullable: true),
                    WpId = table.Column<string>(type: "text", nullable: true),
                    IdCategoriaNavigationId = table.Column<int>(type: "integer", nullable: true),
                    IdSubCategoriaDetalleNavigationId = table.Column<int>(type: "integer", nullable: true),
                    IdSubCategoriaNavigationId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReclamosMunicipalidads", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReclamosMunicipalidads_ReclamosCategoriasMunicipalidads_IdC~",
                        column: x => x.IdCategoriaNavigationId,
                        principalTable: "ReclamosCategoriasMunicipalidads",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReclamosMunicipalidads_ReclamosSubCategoriasDetalleMunicipa~",
                        column: x => x.IdSubCategoriaDetalleNavigationId,
                        principalTable: "ReclamosSubCategoriasDetalleMunicipalidads",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ReclamosMunicipalidads_ReclamosSubCategoriasMunicipalidads_~",
                        column: x => x.IdSubCategoriaNavigationId,
                        principalTable: "ReclamosSubCategoriasMunicipalidads",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "propertiesimagesai",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    propertyid = table.Column<int>(type: "integer", nullable: true),
                    url = table.Column<string>(type: "text", nullable: true),
                    Active = table.Column<bool>(type: "boolean", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("propertiesimagesai_pkey", x => x.id);
                    table.ForeignKey(
                        name: "FK_propertiesimagesai_propertiesai_propertyid",
                        column: x => x.propertyid,
                        principalTable: "propertiesai",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Canales_IdEmpresaNavigationId",
                table: "Canales",
                column: "IdEmpresaNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_Colaboradores_IdEmpresaNavigationId",
                table: "Colaboradores",
                column: "IdEmpresaNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_Colaboradores_IdServicioNavigationId",
                table: "Colaboradores",
                column: "IdServicioNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsultasMotivos_IdEmpresaNavigationId",
                table: "ConsultasMotivos",
                column: "IdEmpresaNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsultasMotivos_IdServicioNavigationId",
                table: "ConsultasMotivos",
                column: "IdServicioNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_Estados_IdEmpresaNavigationId",
                table: "Estados",
                column: "IdEmpresaNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_localitiesai_provinceid",
                table: "localitiesai",
                column: "provinceid");

            migrationBuilder.CreateIndex(
                name: "IX_propertiesai_currencyid",
                table: "propertiesai",
                column: "currencyid");

            migrationBuilder.CreateIndex(
                name: "IX_propertiesai_operationpropertyid",
                table: "propertiesai",
                column: "operationpropertyid");

            migrationBuilder.CreateIndex(
                name: "IX_propertiesai_typepropertyid",
                table: "propertiesai",
                column: "typepropertyid");

            migrationBuilder.CreateIndex(
                name: "IX_propertiesai_zoneid",
                table: "propertiesai",
                column: "zoneid");

            migrationBuilder.CreateIndex(
                name: "IX_propertiesimagesai_propertyid",
                table: "propertiesimagesai",
                column: "propertyid");

            migrationBuilder.CreateIndex(
                name: "IX_Reclamos_IdAsociadoNavigationId",
                table: "Reclamos",
                column: "IdAsociadoNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_Reclamos_IdCanalNavigationId",
                table: "Reclamos",
                column: "IdCanalNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_Reclamos_IdColaboradorNavigationId",
                table: "Reclamos",
                column: "IdColaboradorNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_Reclamos_IdConsultaMotivoNavigationId",
                table: "Reclamos",
                column: "IdConsultaMotivoNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_Reclamos_IdEmpresaNavigationId",
                table: "Reclamos",
                column: "IdEmpresaNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_Reclamos_IdEstadoNavigationId",
                table: "Reclamos",
                column: "IdEstadoNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_Reclamos_IdServicioNavigationId",
                table: "Reclamos",
                column: "IdServicioNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_ReclamosMunicipalidads_IdCategoriaNavigationId",
                table: "ReclamosMunicipalidads",
                column: "IdCategoriaNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_ReclamosMunicipalidads_IdSubCategoriaDetalleNavigationId",
                table: "ReclamosMunicipalidads",
                column: "IdSubCategoriaDetalleNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_ReclamosMunicipalidads_IdSubCategoriaNavigationId",
                table: "ReclamosMunicipalidads",
                column: "IdSubCategoriaNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_ReclamosSubCategoriasDetalleMunicipalidads_IdCategoriaNavig~",
                table: "ReclamosSubCategoriasDetalleMunicipalidads",
                column: "IdCategoriaNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_ReclamosSubCategoriasDetalleMunicipalidads_IdSubCategoriaNa~",
                table: "ReclamosSubCategoriasDetalleMunicipalidads",
                column: "IdSubCategoriaNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_ReclamosSubCategoriasMunicipalidads_IdCategoriaNavigationId",
                table: "ReclamosSubCategoriasMunicipalidads",
                column: "IdCategoriaNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_ReclamosUrbacors_IdClienteNavigationId",
                table: "ReclamosUrbacors",
                column: "IdClienteNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_ReclamosUrbacors_IdTipoReclamoNavigationId",
                table: "ReclamosUrbacors",
                column: "IdTipoReclamoNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_ResolucionesTipos_IdEmpresaNavigationId",
                table: "ResolucionesTipos",
                column: "IdEmpresaNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_ResolucionesTipos_IdServicioNavigationId",
                table: "ResolucionesTipos",
                column: "IdServicioNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_Servicios_IdEmpresaNavigationId",
                table: "Servicios",
                column: "IdEmpresaNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiciosAsociados_IdAsociadoNavigationId",
                table: "ServiciosAsociados",
                column: "IdAsociadoNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiciosAsociados_IdEmpresaNavigationId",
                table: "ServiciosAsociados",
                column: "IdEmpresaNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiciosAsociados_IdServicioNavigationId",
                table: "ServiciosAsociados",
                column: "IdServicioNavigationId");

            migrationBuilder.CreateIndex(
                name: "IX_zonesai_localityid",
                table: "zonesai",
                column: "localityid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Agentquestionsoperationproperties");

            migrationBuilder.DropTable(
                name: "Agentquestionstypeproperties");

            migrationBuilder.DropTable(
                name: "ChatSessions");

            migrationBuilder.DropTable(
                name: "ContactShips");

            migrationBuilder.DropTable(
                name: "Documents");

            migrationBuilder.DropTable(
                name: "Images");

            migrationBuilder.DropTable(
                name: "propertiesimagesai");

            migrationBuilder.DropTable(
                name: "Reclamos");

            migrationBuilder.DropTable(
                name: "ReclamosMunicipalidads");

            migrationBuilder.DropTable(
                name: "ReclamosUrbacors");

            migrationBuilder.DropTable(
                name: "ResolucionesTipos");

            migrationBuilder.DropTable(
                name: "ServiciosAsociados");

            migrationBuilder.DropTable(
                name: "propertiesai");

            migrationBuilder.DropTable(
                name: "Canales");

            migrationBuilder.DropTable(
                name: "Colaboradores");

            migrationBuilder.DropTable(
                name: "ConsultasMotivos");

            migrationBuilder.DropTable(
                name: "Estados");

            migrationBuilder.DropTable(
                name: "ReclamosSubCategoriasDetalleMunicipalidads");

            migrationBuilder.DropTable(
                name: "ClientesUrbacors");

            migrationBuilder.DropTable(
                name: "ReclamosTipoUrbacors");

            migrationBuilder.DropTable(
                name: "Asociados");

            migrationBuilder.DropTable(
                name: "currenciesai");

            migrationBuilder.DropTable(
                name: "operationspropertiesai");

            migrationBuilder.DropTable(
                name: "typespropertiesai");

            migrationBuilder.DropTable(
                name: "zonesai");

            migrationBuilder.DropTable(
                name: "Servicios");

            migrationBuilder.DropTable(
                name: "ReclamosSubCategoriasMunicipalidads");

            migrationBuilder.DropTable(
                name: "localitiesai");

            migrationBuilder.DropTable(
                name: "Empresas");

            migrationBuilder.DropTable(
                name: "ReclamosCategoriasMunicipalidads");

            migrationBuilder.DropTable(
                name: "provincesai");
        }
    }
}
