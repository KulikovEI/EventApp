
-- --------------------------------------------------
-- Entity Designer DDL Script for SQL Server 2005, 2008, 2012 and Azure
-- --------------------------------------------------
-- Date Created: 12/06/2025 19:17:40
-- Generated from EDMX file: C:\Users\eugen\Desktop\EventApp\Model1.edmx
-- --------------------------------------------------

SET QUOTED_IDENTIFIER OFF;
GO
USE [EventApp];
GO
IF SCHEMA_ID(N'dbo') IS NULL EXECUTE(N'CREATE SCHEMA [dbo]');
GO

-- --------------------------------------------------
-- Dropping existing FOREIGN KEY constraints
-- --------------------------------------------------


-- --------------------------------------------------
-- Dropping existing tables
-- --------------------------------------------------


-- --------------------------------------------------
-- Creating all tables
-- --------------------------------------------------


-- --------------------------------------------------
-- Creating all tables
-- --------------------------------------------------

-- Creating table 'Events_'
CREATE TABLE [dbo].[Events_] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Name_] nvarchar(30) check ( Name_!='')  NOT NULL,
    [Type_] nvarchar(20) check ( Type_!='')  NOT NULL,
    [Image_] varbinary(max)  NULL
);
GO

-- Creating table 'Locations'
CREATE TABLE [dbo].[Locations] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Country] nvarchar(15) check ( Country!='')  NOT NULL,
    [City] nvarchar(15) check ( City!='') NOT NULL,
    [Place] nvarchar(20) check ( Place!='') NOT NULL,
    [Event_Id] int  NOT NULL
);
GO

-- Creating table 'Schedules'
CREATE TABLE [dbo].[Schedules] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Date_] date check (Date_>='2025-12-01') NULL,
    [Time_] time(0)  NOT NULL,
    [LocationId] int  NOT NULL
);
GO

-- Creating table 'Tickets'
CREATE TABLE [dbo].[Tickets] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Price] money check (Price >=200)  NOT NULL,
    [Count_] int  NOT NULL default 0,
    [ScheduleId] int  NOT NULL
);
GO

-- Creating table 'OrderTickets'
CREATE TABLE [dbo].[OrderTickets] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Count_] int  NOT NULL default 1,
    [TicketId] int  NOT NULL,
    [VisitorId] int  NOT NULL
);
GO

-- Creating table 'Visitors'
CREATE TABLE [dbo].[Visitors] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [FirstName] nvarchar(15) check ( Firstname!='')  NOT NULL,
    [LastName] nvarchar(15) check ( LastName!='')  NOT NULL,
    [Age] int  check(Age>=16) NOT NULL,
    [Email] nvarchar(30)  NOT NULL unique,
    [GroupId] int  NOT NULL default 4
);
GO

-- Creating table 'Groups'
CREATE TABLE [dbo].[Groups] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Name_] nvarchar(max)  default 'unknown' NOT NULL
);
GO

-- Creating table 'Transport'
CREATE TABLE [dbo].[Transport] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Price] money check (Price >0)  NOT NULL,
    [GroupId] int  NOT NULL,
    [EventId] int  NOT NULL
);
GO

-- Creating table 'EventsArchive'
CREATE TABLE [dbo].[EventsArchive] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Name_] nvarchar(30)  NOT NULL,
    [Type_] nvarchar(20)  NOT NULL,
    [Image_] varbinary(max)  NULL,
    [Date_] date NOT NULL,
    [ArchiveDate] datetime  NOT NULL
);
GO

-- --------------------------------------------------
-- Creating all PRIMARY KEY constraints
-- --------------------------------------------------

-- Creating primary key on [Id] in table 'Events_'
ALTER TABLE [dbo].[Events_]
ADD CONSTRAINT [PK_Events_]
    PRIMARY KEY CLUSTERED ([Id] ASC);
GO

-- Creating primary key on [Id] in table 'Locations'
ALTER TABLE [dbo].[Locations]
ADD CONSTRAINT [PK_Locations]
    PRIMARY KEY CLUSTERED ([Id] ASC);
GO

-- Creating primary key on [Id] in table 'Schedules'
ALTER TABLE [dbo].[Schedules]
ADD CONSTRAINT [PK_Schedules]
    PRIMARY KEY CLUSTERED ([Id] ASC);
GO

-- Creating primary key on [Id] in table 'Tickets'
ALTER TABLE [dbo].[Tickets]
ADD CONSTRAINT [PK_Tickets]
    PRIMARY KEY CLUSTERED ([Id] ASC);
GO

-- Creating primary key on [Id] in table 'OrderTickets'
ALTER TABLE [dbo].[OrderTickets]
ADD CONSTRAINT [PK_OrderTickets]
    PRIMARY KEY CLUSTERED ([Id] ASC);
GO

-- Creating primary key on [Id] in table 'Visitors'
ALTER TABLE [dbo].[Visitors]
ADD CONSTRAINT [PK_Visitors]
    PRIMARY KEY CLUSTERED ([Id] ASC);
GO

-- Creating primary key on [Id] in table 'Groups'
ALTER TABLE [dbo].[Groups]
ADD CONSTRAINT [PK_Groups]
    PRIMARY KEY CLUSTERED ([Id] ASC);
GO

-- Creating primary key on [Id] in table 'Transport'
ALTER TABLE [dbo].[Transport]
ADD CONSTRAINT [PK_Transport]
    PRIMARY KEY CLUSTERED ([Id] ASC);
GO

-- Creating primary key on [Id] in table 'EventsArchive'
ALTER TABLE [dbo].[EventsArchive]
ADD CONSTRAINT [PK_EventsArchive]
    PRIMARY KEY CLUSTERED ([Id] ASC);
GO

-- --------------------------------------------------
-- Creating all FOREIGN KEY constraints
-- --------------------------------------------------

-- Creating foreign key on [Event_Id] in table 'Locations'
ALTER TABLE [dbo].[Locations]
ADD CONSTRAINT [FK_Event_Location]
    FOREIGN KEY ([Event_Id])
    REFERENCES [dbo].[Events_]
        ([Id])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

-- Creating non-clustered index for FOREIGN KEY 'FK_Event_Location'
CREATE INDEX [IX_FK_Event_Location]
ON [dbo].[Locations]
    ([Event_Id]);
GO

-- Creating foreign key on [LocationId] in table 'Schedules'
ALTER TABLE [dbo].[Schedules]
ADD CONSTRAINT [FK_LocationSchedule]
    FOREIGN KEY ([LocationId])
    REFERENCES [dbo].[Locations]
        ([Id])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

-- Creating non-clustered index for FOREIGN KEY 'FK_LocationSchedule'
CREATE INDEX [IX_FK_LocationSchedule]
ON [dbo].[Schedules]
    ([LocationId]);
GO

-- Creating foreign key on [ScheduleId] in table 'Tickets'
ALTER TABLE [dbo].[Tickets]
ADD CONSTRAINT [FK_ScheduleTicket]
    FOREIGN KEY ([ScheduleId])
    REFERENCES [dbo].[Schedules]
        ([Id])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

-- Creating non-clustered index for FOREIGN KEY 'FK_ScheduleTicket'
CREATE INDEX [IX_FK_ScheduleTicket]
ON [dbo].[Tickets]
    ([ScheduleId]);
GO

-- Creating foreign key on [TicketId] in table 'OrderTickets'
ALTER TABLE [dbo].[OrderTickets]
ADD CONSTRAINT [FK_TicketOrderTicket]
    FOREIGN KEY ([TicketId])
    REFERENCES [dbo].[Tickets]
        ([Id])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

-- Creating non-clustered index for FOREIGN KEY 'FK_TicketOrderTicket'
CREATE INDEX [IX_FK_TicketOrderTicket]
ON [dbo].[OrderTickets]
    ([TicketId]);
GO

-- Creating foreign key on [VisitorId] in table 'OrderTickets'
ALTER TABLE [dbo].[OrderTickets]
ADD CONSTRAINT [FK_VisitorOrderTicket]
    FOREIGN KEY ([VisitorId])
    REFERENCES [dbo].[Visitors]
        ([Id])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

-- Creating non-clustered index for FOREIGN KEY 'FK_VisitorOrderTicket'
CREATE INDEX [IX_FK_VisitorOrderTicket]
ON [dbo].[OrderTickets]
    ([VisitorId]);
GO

-- Creating foreign key on [GroupId] in table 'Visitors'
ALTER TABLE [dbo].[Visitors]
ADD CONSTRAINT [FK_GroupVisitor]
    FOREIGN KEY ([GroupId])
    REFERENCES [dbo].[Groups]
        ([Id])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

-- Creating non-clustered index for FOREIGN KEY 'FK_GroupVisitor'
CREATE INDEX [IX_FK_GroupVisitor]
ON [dbo].[Visitors]
    ([GroupId]);
GO

-- Creating foreign key on [GroupId] in table 'Transport'
ALTER TABLE [dbo].[Transport]
ADD CONSTRAINT [FK_GroupTransport]
    FOREIGN KEY ([GroupId])
    REFERENCES [dbo].[Groups]
        ([Id])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

-- Creating non-clustered index for FOREIGN KEY 'FK_GroupTransport'
CREATE INDEX [IX_FK_GroupTransport]
ON [dbo].[Transport]
    ([GroupId]);
GO

-- Creating foreign key on [EventId] in table 'Transport'
ALTER TABLE [dbo].[Transport]
ADD CONSTRAINT [FK_EventTransport]
    FOREIGN KEY ([EventId])
    REFERENCES [dbo].[Events_]
        ([Id])
    ON DELETE NO ACTION ON UPDATE NO ACTION;
GO

-- Creating non-clustered index for FOREIGN KEY 'FK_EventTransport'
CREATE INDEX [IX_FK_EventTransport]
ON [dbo].[Transport]
    ([EventId]);
GO

-- --------------------------------------------------
-- Script has ended
-- --------------------------------------------------