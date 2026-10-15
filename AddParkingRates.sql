START TRANSACTION;

        INSERT INTO "ParkingRates"
            ("VehicleType", "RatePerHour")
        SELECT v."VehicleType", v."RatePerHour"
        FROM (VALUES
            ('Car', 100::numeric),
            ('Bike', 50::numeric),
            ('Van', 150::numeric)
        ) AS v("VehicleType", "RatePerHour")
        WHERE NOT EXISTS (
            SELECT 1
            FROM "ParkingRates" p
            WHERE p."VehicleType" = v."VehicleType"
        );
    

INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20261015045625_AddParkingRates', '10.0.12');

COMMIT;

