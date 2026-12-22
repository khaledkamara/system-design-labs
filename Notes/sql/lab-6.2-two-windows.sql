-- Lab 6.2, optional hands-on part, on SQL Server.
-- Use a test database you can throw away. Open two query windows on it.

-- 1. Set up (run once, in either window).
DROP TABLE IF EXISTS dbo.LabSessions;
CREATE TABLE dbo.LabSessions (
    Id       int NOT NULL PRIMARY KEY,
    Capacity int NOT NULL,
    Booked   int NOT NULL
);
INSERT INTO dbo.LabSessions (Id, Capacity, Booked) VALUES (1, 1, 0);   -- one place left
GO

-- 2. "Read capacity, then update". Paste this into BOTH windows. Run it in window 1, then within
--    10 seconds run it in window 2. Watch both print "Got a place".
SET TRANSACTION ISOLATION LEVEL READ COMMITTED;
BEGIN TRANSACTION;
    DECLARE @booked int, @capacity int;
    SELECT @booked = Booked, @capacity = Capacity FROM dbo.LabSessions WHERE Id = 1;
    IF @booked < @capacity
    BEGIN
        WAITFOR DELAY '00:00:10';   -- everything real code does between the read and the write
        UPDATE dbo.LabSessions SET Booked = Booked + 1 WHERE Id = 1;
        PRINT 'Got a place';
    END
    ELSE PRINT 'Session is full';
COMMIT;
GO

SELECT Id, Capacity, Booked FROM dbo.LabSessions;   -- one place, two patients
GO

-- 3. Reset (run the INSERT in step 1 again after deleting the row), then write YOUR single conditional
--    UPDATE below, run it in both windows, and check @@ROWCOUNT in each: one window should get 0 rows.

GO
