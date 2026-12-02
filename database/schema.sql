CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261130210602_InitialCreate') THEN
    CREATE TABLE "Locations" (
        "Id" uuid NOT NULL,
        "Name" text NOT NULL,
        CONSTRAINT "PK_Locations" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261130210602_InitialCreate') THEN
    CREATE TABLE "ScanRuns" (
        "Id" uuid NOT NULL,
        "StartedAt" timestamp with time zone NOT NULL,
        "CompletedAt" timestamp with time zone,
        "Status" text NOT NULL,
        "ListingsFound" integer NOT NULL,
        "NewSolicitors" integer NOT NULL,
        "Error" text,
        CONSTRAINT "PK_ScanRuns" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261130210602_InitialCreate') THEN
    CREATE TABLE "Solicitors" (
        "Id" uuid NOT NULL,
        "ProfileUrl" text NOT NULL,
        "Name" text NOT NULL,
        "Address" text NOT NULL,
        "Postcode" text,
        "Phone" text,
        "Website" text,
        "Rating" numeric(2,1),
        "ReviewCount" integer NOT NULL,
        "QualityMarks" text[] NOT NULL,
        "IsFeatured" boolean NOT NULL,
        "FirstSeenAt" timestamp with time zone NOT NULL,
        "LastSeenAt" timestamp with time zone NOT NULL,
        CONSTRAINT "PK_Solicitors" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261130210602_InitialCreate') THEN
    CREATE TABLE "LocationSolicitor" (
        "LocationsId" uuid NOT NULL,
        "SolicitorsId" uuid NOT NULL,
        CONSTRAINT "PK_LocationSolicitor" PRIMARY KEY ("LocationsId", "SolicitorsId"),
        CONSTRAINT "FK_LocationSolicitor_Locations_LocationsId" FOREIGN KEY ("LocationsId") REFERENCES "Locations" ("Id") ON DELETE CASCADE,
        CONSTRAINT "FK_LocationSolicitor_Solicitors_SolicitorsId" FOREIGN KEY ("SolicitorsId") REFERENCES "Solicitors" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261130210602_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_Locations_Name" ON "Locations" ("Name");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261130210602_InitialCreate') THEN
    CREATE INDEX "IX_LocationSolicitor_SolicitorsId" ON "LocationSolicitor" ("SolicitorsId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261130210602_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_Solicitors_ProfileUrl_Address" ON "Solicitors" ("ProfileUrl", "Address");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261130210602_InitialCreate') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261130210602_InitialCreate', '10.0.15');
    END IF;
END $EF$;
COMMIT;


-- Initial data: the default locations to search.
-- The application adds these itself on first start; they are here so the script is complete on its own.
INSERT INTO "Locations" ("Id", "Name")
SELECT gen_random_uuid(), name
FROM (VALUES ('London'), ('Birmingham'), ('Leeds'), ('Manchester'),
             ('Sheffield'), ('Bradford'), ('Liverpool'), ('Bristol')) AS defaults(name)
WHERE NOT EXISTS (SELECT 1 FROM "Locations");
