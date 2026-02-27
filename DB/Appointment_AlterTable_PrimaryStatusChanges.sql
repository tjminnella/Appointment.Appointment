/*	Author:			Thomas Minnella
*	Date:			10/02/2023
*	Purpose:		Alter table script for the Appointment_PrimaryStatusChanges
*	Description:	Changes name of columns to generic and add type,
*                   set previous records to primary type
*	Ticket:			WCD-2165
*/

-- -----------------------------------------------------
-- Table `Appointment_PrimaryStatusChanges`
-- -----------------------------------------------------

ALTER TABLE `Appointment_PrimaryStatusChanges` 
CHANGE COLUMN `CurrentPrimaryStatus` `CurrentStatusId` int(11) NOT NULL,
CHANGE COLUMN `NewPrimaryStatus` `NewStatusId` int(11) NOT NULL,
ADD COLUMN `StatusType` varchar(50) CHARACTER SET utf8 NOT NULL AFTER `AppointmentId`;

update `Appointment_PrimaryStatusChanges` SET `StatusType` = 'primary';

select * from `Appointment_PrimaryStatusChanges`;