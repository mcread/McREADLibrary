
CREATE VIEW [Employee_xpoView] AS
	SELECT
		[IdentityId],
		[EmployeeId],
		[EmployeeName],
		[FirstName],
		[MiddleName],
		[LastName],
		[Suffix],
		[HasPayroll],
		[JobPositionCode],
		[OfficeCode],
		[JobStatus],
		[PayType],
		[HireDate],
		[RestDay],
		[RegularHours],
		[VacationLeaveBalance],
		[SickLeaveBalance],
		[IsActive],
		[IDNo],
		[Pin_No],
		[IsNonPunching],
		[ShiftCode],
		[IsFollowSched],
		[IsAutoOverTime],
		[Day26],
		[Day27],
		[Day28],
		[Day29],
		[Day30],
		[Day31],
		[Day01],
		[Day02],
		[Day03],
		[Day04],
		[Day05],
		[Day06],
		[Day07],
		[Day08],
		[Day09],
		[Day10],
		[Day11],
		[Day12],
		[Day13],
		[Day14],
		[Day15],
		[Day16],
		[Day17],
		[Day18],
		[Day19],
		[Day20],
		[Day21],
		[Day22],
		[Day23],
		[Day24],
		[Day25],
		[IsPassOnly],
		[PersonnelType],
		[IsAllowOverTime],
		[BirthDate],
		[IsRecordTimeEntries],
		[BreakTimeAllowed],
		[IsAllowNoTimeIn],
		[IsAllowNoTimeOut],
		[Photo],
		[DateOut],
		[RFCardNumber],
		[EnrolledPhoto],
		[IsEnrolled],
		[OptimisticLockField],
		[GCRecord]
	FROM [Employee]
GO
CREATE PROCEDURE [sp_Employee_xpoView_insert]
	@IdentityId int,
	@EmployeeId int,
	@EmployeeName nvarchar(100),
	@FirstName nvarchar(50),
	@MiddleName nvarchar(50),
	@LastName nvarchar(50),
	@Suffix nvarchar(10),
	@HasPayroll bit,
	@JobPositionCode int,
	@OfficeCode nvarchar(5),
	@JobStatus nvarchar(15),
	@PayType nvarchar(10),
	@HireDate datetime,
	@RestDay nvarchar(3),
	@RegularHours double precision,
	@VacationLeaveBalance double precision,
	@SickLeaveBalance double precision,
	@IsActive bit,
	@IDNo nvarchar(5),
	@Pin_No nvarchar(8),
	@IsNonPunching bit,
	@ShiftCode nvarchar(2),
	@IsFollowSched bit,
	@IsAutoOverTime bit,
	@Day26 nvarchar(2),
	@Day27 nvarchar(2),
	@Day28 nvarchar(2),
	@Day29 nvarchar(2),
	@Day30 nvarchar(2),
	@Day31 nvarchar(2),
	@Day01 nvarchar(2),
	@Day02 nvarchar(2),
	@Day03 nvarchar(2),
	@Day04 nvarchar(2),
	@Day05 nvarchar(2),
	@Day06 nvarchar(2),
	@Day07 nvarchar(2),
	@Day08 nvarchar(2),
	@Day09 nvarchar(2),
	@Day10 nvarchar(2),
	@Day11 nvarchar(2),
	@Day12 nvarchar(2),
	@Day13 nvarchar(2),
	@Day14 nvarchar(2),
	@Day15 nvarchar(2),
	@Day16 nvarchar(2),
	@Day17 nvarchar(2),
	@Day18 nvarchar(2),
	@Day19 nvarchar(2),
	@Day20 nvarchar(2),
	@Day21 nvarchar(2),
	@Day22 nvarchar(2),
	@Day23 nvarchar(2),
	@Day24 nvarchar(2),
	@Day25 nvarchar(2),
	@IsPassOnly bit,
	@PersonnelType nvarchar(1),
	@IsAllowOverTime double precision,
	@BirthDate datetime,
	@IsRecordTimeEntries bit,
	@BreakTimeAllowed double precision,
	@IsAllowNoTimeIn bit,
	@IsAllowNoTimeOut bit,
	@Photo varbinary(max),
	@DateOut datetime,
	@RFCardNumber nvarchar(16),
	@EnrolledPhoto varbinary(max),
	@IsEnrolled bit,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [Employee](
			[IdentityId],
			[EmployeeId],
			[EmployeeName],
			[FirstName],
			[MiddleName],
			[LastName],
			[Suffix],
			[HasPayroll],
			[JobPositionCode],
			[OfficeCode],
			[JobStatus],
			[PayType],
			[HireDate],
			[RestDay],
			[RegularHours],
			[VacationLeaveBalance],
			[SickLeaveBalance],
			[IsActive],
			[IDNo],
			[Pin_No],
			[IsNonPunching],
			[ShiftCode],
			[IsFollowSched],
			[IsAutoOverTime],
			[Day26],
			[Day27],
			[Day28],
			[Day29],
			[Day30],
			[Day31],
			[Day01],
			[Day02],
			[Day03],
			[Day04],
			[Day05],
			[Day06],
			[Day07],
			[Day08],
			[Day09],
			[Day10],
			[Day11],
			[Day12],
			[Day13],
			[Day14],
			[Day15],
			[Day16],
			[Day17],
			[Day18],
			[Day19],
			[Day20],
			[Day21],
			[Day22],
			[Day23],
			[Day24],
			[Day25],
			[IsPassOnly],
			[PersonnelType],
			[IsAllowOverTime],
			[BirthDate],
			[IsRecordTimeEntries],
			[BreakTimeAllowed],
			[IsAllowNoTimeIn],
			[IsAllowNoTimeOut],
			[Photo],
			[DateOut],
			[RFCardNumber],
			[EnrolledPhoto],
			[IsEnrolled],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@IdentityId,
			@EmployeeId,
			@EmployeeName,
			@FirstName,
			@MiddleName,
			@LastName,
			@Suffix,
			@HasPayroll,
			@JobPositionCode,
			@OfficeCode,
			@JobStatus,
			@PayType,
			@HireDate,
			@RestDay,
			@RegularHours,
			@VacationLeaveBalance,
			@SickLeaveBalance,
			@IsActive,
			@IDNo,
			@Pin_No,
			@IsNonPunching,
			@ShiftCode,
			@IsFollowSched,
			@IsAutoOverTime,
			@Day26,
			@Day27,
			@Day28,
			@Day29,
			@Day30,
			@Day31,
			@Day01,
			@Day02,
			@Day03,
			@Day04,
			@Day05,
			@Day06,
			@Day07,
			@Day08,
			@Day09,
			@Day10,
			@Day11,
			@Day12,
			@Day13,
			@Day14,
			@Day15,
			@Day16,
			@Day17,
			@Day18,
			@Day19,
			@Day20,
			@Day21,
			@Day22,
			@Day23,
			@Day24,
			@Day25,
			@IsPassOnly,
			@PersonnelType,
			@IsAllowOverTime,
			@BirthDate,
			@IsRecordTimeEntries,
			@BreakTimeAllowed,
			@IsAllowNoTimeIn,
			@IsAllowNoTimeOut,
			@Photo,
			@DateOut,
			@RFCardNumber,
			@EnrolledPhoto,
			@IsEnrolled,
			@OptimisticLockField,
			@GCRecord
		);
	END TRY
	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(4000);
		DECLARE @ErrorSeverity INT;
		DECLARE @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(),
			@ErrorSeverity = ERROR_SEVERITY(),
			@ErrorState = ERROR_STATE();
		RAISERROR(
			@ErrorMessage,
			@ErrorSeverity,
			@ErrorState
		);
	END CATCH
END
GO
CREATE PROCEDURE [sp_Employee_xpoView_update]
	@EmployeeId int,
	@old_IdentityId int,
	@IdentityId int,
	@old_EmployeeName nvarchar(100),
	@EmployeeName nvarchar(100),
	@old_FirstName nvarchar(50),
	@FirstName nvarchar(50),
	@old_MiddleName nvarchar(50),
	@MiddleName nvarchar(50),
	@old_LastName nvarchar(50),
	@LastName nvarchar(50),
	@old_Suffix nvarchar(10),
	@Suffix nvarchar(10),
	@old_HasPayroll bit,
	@HasPayroll bit,
	@old_JobPositionCode int,
	@JobPositionCode int,
	@old_OfficeCode nvarchar(5),
	@OfficeCode nvarchar(5),
	@old_JobStatus nvarchar(15),
	@JobStatus nvarchar(15),
	@old_PayType nvarchar(10),
	@PayType nvarchar(10),
	@old_HireDate datetime,
	@HireDate datetime,
	@old_RestDay nvarchar(3),
	@RestDay nvarchar(3),
	@old_RegularHours double precision,
	@RegularHours double precision,
	@old_VacationLeaveBalance double precision,
	@VacationLeaveBalance double precision,
	@old_SickLeaveBalance double precision,
	@SickLeaveBalance double precision,
	@old_IsActive bit,
	@IsActive bit,
	@old_IDNo nvarchar(5),
	@IDNo nvarchar(5),
	@old_Pin_No nvarchar(8),
	@Pin_No nvarchar(8),
	@old_IsNonPunching bit,
	@IsNonPunching bit,
	@old_ShiftCode nvarchar(2),
	@ShiftCode nvarchar(2),
	@old_IsFollowSched bit,
	@IsFollowSched bit,
	@old_IsAutoOverTime bit,
	@IsAutoOverTime bit,
	@old_Day26 nvarchar(2),
	@Day26 nvarchar(2),
	@old_Day27 nvarchar(2),
	@Day27 nvarchar(2),
	@old_Day28 nvarchar(2),
	@Day28 nvarchar(2),
	@old_Day29 nvarchar(2),
	@Day29 nvarchar(2),
	@old_Day30 nvarchar(2),
	@Day30 nvarchar(2),
	@old_Day31 nvarchar(2),
	@Day31 nvarchar(2),
	@old_Day01 nvarchar(2),
	@Day01 nvarchar(2),
	@old_Day02 nvarchar(2),
	@Day02 nvarchar(2),
	@old_Day03 nvarchar(2),
	@Day03 nvarchar(2),
	@old_Day04 nvarchar(2),
	@Day04 nvarchar(2),
	@old_Day05 nvarchar(2),
	@Day05 nvarchar(2),
	@old_Day06 nvarchar(2),
	@Day06 nvarchar(2),
	@old_Day07 nvarchar(2),
	@Day07 nvarchar(2),
	@old_Day08 nvarchar(2),
	@Day08 nvarchar(2),
	@old_Day09 nvarchar(2),
	@Day09 nvarchar(2),
	@old_Day10 nvarchar(2),
	@Day10 nvarchar(2),
	@old_Day11 nvarchar(2),
	@Day11 nvarchar(2),
	@old_Day12 nvarchar(2),
	@Day12 nvarchar(2),
	@old_Day13 nvarchar(2),
	@Day13 nvarchar(2),
	@old_Day14 nvarchar(2),
	@Day14 nvarchar(2),
	@old_Day15 nvarchar(2),
	@Day15 nvarchar(2),
	@old_Day16 nvarchar(2),
	@Day16 nvarchar(2),
	@old_Day17 nvarchar(2),
	@Day17 nvarchar(2),
	@old_Day18 nvarchar(2),
	@Day18 nvarchar(2),
	@old_Day19 nvarchar(2),
	@Day19 nvarchar(2),
	@old_Day20 nvarchar(2),
	@Day20 nvarchar(2),
	@old_Day21 nvarchar(2),
	@Day21 nvarchar(2),
	@old_Day22 nvarchar(2),
	@Day22 nvarchar(2),
	@old_Day23 nvarchar(2),
	@Day23 nvarchar(2),
	@old_Day24 nvarchar(2),
	@Day24 nvarchar(2),
	@old_Day25 nvarchar(2),
	@Day25 nvarchar(2),
	@old_IsPassOnly bit,
	@IsPassOnly bit,
	@old_PersonnelType nvarchar(1),
	@PersonnelType nvarchar(1),
	@old_IsAllowOverTime double precision,
	@IsAllowOverTime double precision,
	@old_BirthDate datetime,
	@BirthDate datetime,
	@old_IsRecordTimeEntries bit,
	@IsRecordTimeEntries bit,
	@old_BreakTimeAllowed double precision,
	@BreakTimeAllowed double precision,
	@old_IsAllowNoTimeIn bit,
	@IsAllowNoTimeIn bit,
	@old_IsAllowNoTimeOut bit,
	@IsAllowNoTimeOut bit,
	@old_Photo varbinary(max),
	@Photo varbinary(max),
	@old_DateOut datetime,
	@DateOut datetime,
	@old_RFCardNumber nvarchar(16),
	@RFCardNumber nvarchar(16),
	@old_EnrolledPhoto varbinary(max),
	@EnrolledPhoto varbinary(max),
	@old_IsEnrolled bit,
	@IsEnrolled bit,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [Employee] SET
		[IdentityId]=@IdentityId,
		[EmployeeName]=@EmployeeName,
		[FirstName]=@FirstName,
		[MiddleName]=@MiddleName,
		[LastName]=@LastName,
		[Suffix]=@Suffix,
		[HasPayroll]=@HasPayroll,
		[JobPositionCode]=@JobPositionCode,
		[OfficeCode]=@OfficeCode,
		[JobStatus]=@JobStatus,
		[PayType]=@PayType,
		[HireDate]=@HireDate,
		[RestDay]=@RestDay,
		[RegularHours]=@RegularHours,
		[VacationLeaveBalance]=@VacationLeaveBalance,
		[SickLeaveBalance]=@SickLeaveBalance,
		[IsActive]=@IsActive,
		[IDNo]=@IDNo,
		[Pin_No]=@Pin_No,
		[IsNonPunching]=@IsNonPunching,
		[ShiftCode]=@ShiftCode,
		[IsFollowSched]=@IsFollowSched,
		[IsAutoOverTime]=@IsAutoOverTime,
		[Day26]=@Day26,
		[Day27]=@Day27,
		[Day28]=@Day28,
		[Day29]=@Day29,
		[Day30]=@Day30,
		[Day31]=@Day31,
		[Day01]=@Day01,
		[Day02]=@Day02,
		[Day03]=@Day03,
		[Day04]=@Day04,
		[Day05]=@Day05,
		[Day06]=@Day06,
		[Day07]=@Day07,
		[Day08]=@Day08,
		[Day09]=@Day09,
		[Day10]=@Day10,
		[Day11]=@Day11,
		[Day12]=@Day12,
		[Day13]=@Day13,
		[Day14]=@Day14,
		[Day15]=@Day15,
		[Day16]=@Day16,
		[Day17]=@Day17,
		[Day18]=@Day18,
		[Day19]=@Day19,
		[Day20]=@Day20,
		[Day21]=@Day21,
		[Day22]=@Day22,
		[Day23]=@Day23,
		[Day24]=@Day24,
		[Day25]=@Day25,
		[IsPassOnly]=@IsPassOnly,
		[PersonnelType]=@PersonnelType,
		[IsAllowOverTime]=@IsAllowOverTime,
		[BirthDate]=@BirthDate,
		[IsRecordTimeEntries]=@IsRecordTimeEntries,
		[BreakTimeAllowed]=@BreakTimeAllowed,
		[IsAllowNoTimeIn]=@IsAllowNoTimeIn,
		[IsAllowNoTimeOut]=@IsAllowNoTimeOut,
		[Photo]=@Photo,
		[DateOut]=@DateOut,
		[RFCardNumber]=@RFCardNumber,
		[EnrolledPhoto]=@EnrolledPhoto,
		[IsEnrolled]=@IsEnrolled,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[EmployeeId] = @EmployeeId
GO
CREATE PROCEDURE [sp_Employee_xpoView_delete]
	@EmployeeId int,
	@old_IdentityId int,
	@old_EmployeeName nvarchar(100),
	@old_FirstName nvarchar(50),
	@old_MiddleName nvarchar(50),
	@old_LastName nvarchar(50),
	@old_Suffix nvarchar(10),
	@old_HasPayroll bit,
	@old_JobPositionCode int,
	@old_OfficeCode nvarchar(5),
	@old_JobStatus nvarchar(15),
	@old_PayType nvarchar(10),
	@old_HireDate datetime,
	@old_RestDay nvarchar(3),
	@old_RegularHours double precision,
	@old_VacationLeaveBalance double precision,
	@old_SickLeaveBalance double precision,
	@old_IsActive bit,
	@old_IDNo nvarchar(5),
	@old_Pin_No nvarchar(8),
	@old_IsNonPunching bit,
	@old_ShiftCode nvarchar(2),
	@old_IsFollowSched bit,
	@old_IsAutoOverTime bit,
	@old_Day26 nvarchar(2),
	@old_Day27 nvarchar(2),
	@old_Day28 nvarchar(2),
	@old_Day29 nvarchar(2),
	@old_Day30 nvarchar(2),
	@old_Day31 nvarchar(2),
	@old_Day01 nvarchar(2),
	@old_Day02 nvarchar(2),
	@old_Day03 nvarchar(2),
	@old_Day04 nvarchar(2),
	@old_Day05 nvarchar(2),
	@old_Day06 nvarchar(2),
	@old_Day07 nvarchar(2),
	@old_Day08 nvarchar(2),
	@old_Day09 nvarchar(2),
	@old_Day10 nvarchar(2),
	@old_Day11 nvarchar(2),
	@old_Day12 nvarchar(2),
	@old_Day13 nvarchar(2),
	@old_Day14 nvarchar(2),
	@old_Day15 nvarchar(2),
	@old_Day16 nvarchar(2),
	@old_Day17 nvarchar(2),
	@old_Day18 nvarchar(2),
	@old_Day19 nvarchar(2),
	@old_Day20 nvarchar(2),
	@old_Day21 nvarchar(2),
	@old_Day22 nvarchar(2),
	@old_Day23 nvarchar(2),
	@old_Day24 nvarchar(2),
	@old_Day25 nvarchar(2),
	@old_IsPassOnly bit,
	@old_PersonnelType nvarchar(1),
	@old_IsAllowOverTime double precision,
	@old_BirthDate datetime,
	@old_IsRecordTimeEntries bit,
	@old_BreakTimeAllowed double precision,
	@old_IsAllowNoTimeIn bit,
	@old_IsAllowNoTimeOut bit,
	@old_Photo varbinary(max),
	@old_DateOut datetime,
	@old_RFCardNumber nvarchar(16),
	@old_EnrolledPhoto varbinary(max),
	@old_IsEnrolled bit,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [Employee] WHERE
		[EmployeeId] = @EmployeeId
GO
CREATE TRIGGER [t_Employee_xpoView_insert]
ON [Employee_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[IdentityId],
			[EmployeeId],
			[EmployeeName],
			[FirstName],
			[MiddleName],
			[LastName],
			[Suffix],
			[HasPayroll],
			[JobPositionCode],
			[OfficeCode],
			[JobStatus],
			[PayType],
			[HireDate],
			[RestDay],
			[RegularHours],
			[VacationLeaveBalance],
			[SickLeaveBalance],
			[IsActive],
			[IDNo],
			[Pin_No],
			[IsNonPunching],
			[ShiftCode],
			[IsFollowSched],
			[IsAutoOverTime],
			[Day26],
			[Day27],
			[Day28],
			[Day29],
			[Day30],
			[Day31],
			[Day01],
			[Day02],
			[Day03],
			[Day04],
			[Day05],
			[Day06],
			[Day07],
			[Day08],
			[Day09],
			[Day10],
			[Day11],
			[Day12],
			[Day13],
			[Day14],
			[Day15],
			[Day16],
			[Day17],
			[Day18],
			[Day19],
			[Day20],
			[Day21],
			[Day22],
			[Day23],
			[Day24],
			[Day25],
			[IsPassOnly],
			[PersonnelType],
			[IsAllowOverTime],
			[BirthDate],
			[IsRecordTimeEntries],
			[BreakTimeAllowed],
			[IsAllowNoTimeIn],
			[IsAllowNoTimeOut],
			[Photo],
			[DateOut],
			[RFCardNumber],
			[EnrolledPhoto],
			[IsEnrolled],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @IdentityId int
	DECLARE @EmployeeId int
	DECLARE @EmployeeName nvarchar(100)
	DECLARE @FirstName nvarchar(50)
	DECLARE @MiddleName nvarchar(50)
	DECLARE @LastName nvarchar(50)
	DECLARE @Suffix nvarchar(10)
	DECLARE @HasPayroll bit
	DECLARE @JobPositionCode int
	DECLARE @OfficeCode nvarchar(5)
	DECLARE @JobStatus nvarchar(15)
	DECLARE @PayType nvarchar(10)
	DECLARE @HireDate datetime
	DECLARE @RestDay nvarchar(3)
	DECLARE @RegularHours double precision
	DECLARE @VacationLeaveBalance double precision
	DECLARE @SickLeaveBalance double precision
	DECLARE @IsActive bit
	DECLARE @IDNo nvarchar(5)
	DECLARE @Pin_No nvarchar(8)
	DECLARE @IsNonPunching bit
	DECLARE @ShiftCode nvarchar(2)
	DECLARE @IsFollowSched bit
	DECLARE @IsAutoOverTime bit
	DECLARE @Day26 nvarchar(2)
	DECLARE @Day27 nvarchar(2)
	DECLARE @Day28 nvarchar(2)
	DECLARE @Day29 nvarchar(2)
	DECLARE @Day30 nvarchar(2)
	DECLARE @Day31 nvarchar(2)
	DECLARE @Day01 nvarchar(2)
	DECLARE @Day02 nvarchar(2)
	DECLARE @Day03 nvarchar(2)
	DECLARE @Day04 nvarchar(2)
	DECLARE @Day05 nvarchar(2)
	DECLARE @Day06 nvarchar(2)
	DECLARE @Day07 nvarchar(2)
	DECLARE @Day08 nvarchar(2)
	DECLARE @Day09 nvarchar(2)
	DECLARE @Day10 nvarchar(2)
	DECLARE @Day11 nvarchar(2)
	DECLARE @Day12 nvarchar(2)
	DECLARE @Day13 nvarchar(2)
	DECLARE @Day14 nvarchar(2)
	DECLARE @Day15 nvarchar(2)
	DECLARE @Day16 nvarchar(2)
	DECLARE @Day17 nvarchar(2)
	DECLARE @Day18 nvarchar(2)
	DECLARE @Day19 nvarchar(2)
	DECLARE @Day20 nvarchar(2)
	DECLARE @Day21 nvarchar(2)
	DECLARE @Day22 nvarchar(2)
	DECLARE @Day23 nvarchar(2)
	DECLARE @Day24 nvarchar(2)
	DECLARE @Day25 nvarchar(2)
	DECLARE @IsPassOnly bit
	DECLARE @PersonnelType nvarchar(1)
	DECLARE @IsAllowOverTime double precision
	DECLARE @BirthDate datetime
	DECLARE @IsRecordTimeEntries bit
	DECLARE @BreakTimeAllowed double precision
	DECLARE @IsAllowNoTimeIn bit
	DECLARE @IsAllowNoTimeOut bit
	DECLARE @Photo varbinary(max)
	DECLARE @DateOut datetime
	DECLARE @RFCardNumber nvarchar(16)
	DECLARE @EnrolledPhoto varbinary(max)
	DECLARE @IsEnrolled bit
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@IdentityId,
		@EmployeeId,
		@EmployeeName,
		@FirstName,
		@MiddleName,
		@LastName,
		@Suffix,
		@HasPayroll,
		@JobPositionCode,
		@OfficeCode,
		@JobStatus,
		@PayType,
		@HireDate,
		@RestDay,
		@RegularHours,
		@VacationLeaveBalance,
		@SickLeaveBalance,
		@IsActive,
		@IDNo,
		@Pin_No,
		@IsNonPunching,
		@ShiftCode,
		@IsFollowSched,
		@IsAutoOverTime,
		@Day26,
		@Day27,
		@Day28,
		@Day29,
		@Day30,
		@Day31,
		@Day01,
		@Day02,
		@Day03,
		@Day04,
		@Day05,
		@Day06,
		@Day07,
		@Day08,
		@Day09,
		@Day10,
		@Day11,
		@Day12,
		@Day13,
		@Day14,
		@Day15,
		@Day16,
		@Day17,
		@Day18,
		@Day19,
		@Day20,
		@Day21,
		@Day22,
		@Day23,
		@Day24,
		@Day25,
		@IsPassOnly,
		@PersonnelType,
		@IsAllowOverTime,
		@BirthDate,
		@IsRecordTimeEntries,
		@BreakTimeAllowed,
		@IsAllowNoTimeIn,
		@IsAllowNoTimeOut,
		@Photo,
		@DateOut,
		@RFCardNumber,
		@EnrolledPhoto,
		@IsEnrolled,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Employee_xpoView_insert]
			@IdentityId,
			@EmployeeId,
			@EmployeeName,
			@FirstName,
			@MiddleName,
			@LastName,
			@Suffix,
			@HasPayroll,
			@JobPositionCode,
			@OfficeCode,
			@JobStatus,
			@PayType,
			@HireDate,
			@RestDay,
			@RegularHours,
			@VacationLeaveBalance,
			@SickLeaveBalance,
			@IsActive,
			@IDNo,
			@Pin_No,
			@IsNonPunching,
			@ShiftCode,
			@IsFollowSched,
			@IsAutoOverTime,
			@Day26,
			@Day27,
			@Day28,
			@Day29,
			@Day30,
			@Day31,
			@Day01,
			@Day02,
			@Day03,
			@Day04,
			@Day05,
			@Day06,
			@Day07,
			@Day08,
			@Day09,
			@Day10,
			@Day11,
			@Day12,
			@Day13,
			@Day14,
			@Day15,
			@Day16,
			@Day17,
			@Day18,
			@Day19,
			@Day20,
			@Day21,
			@Day22,
			@Day23,
			@Day24,
			@Day25,
			@IsPassOnly,
			@PersonnelType,
			@IsAllowOverTime,
			@BirthDate,
			@IsRecordTimeEntries,
			@BreakTimeAllowed,
			@IsAllowNoTimeIn,
			@IsAllowNoTimeOut,
			@Photo,
			@DateOut,
			@RFCardNumber,
			@EnrolledPhoto,
			@IsEnrolled,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@IdentityId,
			@EmployeeId,
			@EmployeeName,
			@FirstName,
			@MiddleName,
			@LastName,
			@Suffix,
			@HasPayroll,
			@JobPositionCode,
			@OfficeCode,
			@JobStatus,
			@PayType,
			@HireDate,
			@RestDay,
			@RegularHours,
			@VacationLeaveBalance,
			@SickLeaveBalance,
			@IsActive,
			@IDNo,
			@Pin_No,
			@IsNonPunching,
			@ShiftCode,
			@IsFollowSched,
			@IsAutoOverTime,
			@Day26,
			@Day27,
			@Day28,
			@Day29,
			@Day30,
			@Day31,
			@Day01,
			@Day02,
			@Day03,
			@Day04,
			@Day05,
			@Day06,
			@Day07,
			@Day08,
			@Day09,
			@Day10,
			@Day11,
			@Day12,
			@Day13,
			@Day14,
			@Day15,
			@Day16,
			@Day17,
			@Day18,
			@Day19,
			@Day20,
			@Day21,
			@Day22,
			@Day23,
			@Day24,
			@Day25,
			@IsPassOnly,
			@PersonnelType,
			@IsAllowOverTime,
			@BirthDate,
			@IsRecordTimeEntries,
			@BreakTimeAllowed,
			@IsAllowNoTimeIn,
			@IsAllowNoTimeOut,
			@Photo,
			@DateOut,
			@RFCardNumber,
			@EnrolledPhoto,
			@IsEnrolled,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_Employee_xpoView_update]
ON [Employee_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[EmployeeId],
			d.[IdentityId] as [old_IdentityId],
			i.[IdentityId],
			d.[EmployeeName] as [old_EmployeeName],
			i.[EmployeeName],
			d.[FirstName] as [old_FirstName],
			i.[FirstName],
			d.[MiddleName] as [old_MiddleName],
			i.[MiddleName],
			d.[LastName] as [old_LastName],
			i.[LastName],
			d.[Suffix] as [old_Suffix],
			i.[Suffix],
			d.[HasPayroll] as [old_HasPayroll],
			i.[HasPayroll],
			d.[JobPositionCode] as [old_JobPositionCode],
			i.[JobPositionCode],
			d.[OfficeCode] as [old_OfficeCode],
			i.[OfficeCode],
			d.[JobStatus] as [old_JobStatus],
			i.[JobStatus],
			d.[PayType] as [old_PayType],
			i.[PayType],
			d.[HireDate] as [old_HireDate],
			i.[HireDate],
			d.[RestDay] as [old_RestDay],
			i.[RestDay],
			d.[RegularHours] as [old_RegularHours],
			i.[RegularHours],
			d.[VacationLeaveBalance] as [old_VacationLeaveBalance],
			i.[VacationLeaveBalance],
			d.[SickLeaveBalance] as [old_SickLeaveBalance],
			i.[SickLeaveBalance],
			d.[IsActive] as [old_IsActive],
			i.[IsActive],
			d.[IDNo] as [old_IDNo],
			i.[IDNo],
			d.[Pin_No] as [old_Pin_No],
			i.[Pin_No],
			d.[IsNonPunching] as [old_IsNonPunching],
			i.[IsNonPunching],
			d.[ShiftCode] as [old_ShiftCode],
			i.[ShiftCode],
			d.[IsFollowSched] as [old_IsFollowSched],
			i.[IsFollowSched],
			d.[IsAutoOverTime] as [old_IsAutoOverTime],
			i.[IsAutoOverTime],
			d.[Day26] as [old_Day26],
			i.[Day26],
			d.[Day27] as [old_Day27],
			i.[Day27],
			d.[Day28] as [old_Day28],
			i.[Day28],
			d.[Day29] as [old_Day29],
			i.[Day29],
			d.[Day30] as [old_Day30],
			i.[Day30],
			d.[Day31] as [old_Day31],
			i.[Day31],
			d.[Day01] as [old_Day01],
			i.[Day01],
			d.[Day02] as [old_Day02],
			i.[Day02],
			d.[Day03] as [old_Day03],
			i.[Day03],
			d.[Day04] as [old_Day04],
			i.[Day04],
			d.[Day05] as [old_Day05],
			i.[Day05],
			d.[Day06] as [old_Day06],
			i.[Day06],
			d.[Day07] as [old_Day07],
			i.[Day07],
			d.[Day08] as [old_Day08],
			i.[Day08],
			d.[Day09] as [old_Day09],
			i.[Day09],
			d.[Day10] as [old_Day10],
			i.[Day10],
			d.[Day11] as [old_Day11],
			i.[Day11],
			d.[Day12] as [old_Day12],
			i.[Day12],
			d.[Day13] as [old_Day13],
			i.[Day13],
			d.[Day14] as [old_Day14],
			i.[Day14],
			d.[Day15] as [old_Day15],
			i.[Day15],
			d.[Day16] as [old_Day16],
			i.[Day16],
			d.[Day17] as [old_Day17],
			i.[Day17],
			d.[Day18] as [old_Day18],
			i.[Day18],
			d.[Day19] as [old_Day19],
			i.[Day19],
			d.[Day20] as [old_Day20],
			i.[Day20],
			d.[Day21] as [old_Day21],
			i.[Day21],
			d.[Day22] as [old_Day22],
			i.[Day22],
			d.[Day23] as [old_Day23],
			i.[Day23],
			d.[Day24] as [old_Day24],
			i.[Day24],
			d.[Day25] as [old_Day25],
			i.[Day25],
			d.[IsPassOnly] as [old_IsPassOnly],
			i.[IsPassOnly],
			d.[PersonnelType] as [old_PersonnelType],
			i.[PersonnelType],
			d.[IsAllowOverTime] as [old_IsAllowOverTime],
			i.[IsAllowOverTime],
			d.[BirthDate] as [old_BirthDate],
			i.[BirthDate],
			d.[IsRecordTimeEntries] as [old_IsRecordTimeEntries],
			i.[IsRecordTimeEntries],
			d.[BreakTimeAllowed] as [old_BreakTimeAllowed],
			i.[BreakTimeAllowed],
			d.[IsAllowNoTimeIn] as [old_IsAllowNoTimeIn],
			i.[IsAllowNoTimeIn],
			d.[IsAllowNoTimeOut] as [old_IsAllowNoTimeOut],
			i.[IsAllowNoTimeOut],
			d.[Photo] as [old_Photo],
			i.[Photo],
			d.[DateOut] as [old_DateOut],
			i.[DateOut],
			d.[RFCardNumber] as [old_RFCardNumber],
			i.[RFCardNumber],
			d.[EnrolledPhoto] as [old_EnrolledPhoto],
			i.[EnrolledPhoto],
			d.[IsEnrolled] as [old_IsEnrolled],
			i.[IsEnrolled],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[EmployeeId] = d.[EmployeeId]
	OPEN @cur
	DECLARE @EmployeeId int
	DECLARE @old_IdentityId int
	DECLARE @IdentityId int
	DECLARE @old_EmployeeName nvarchar(100)
	DECLARE @EmployeeName nvarchar(100)
	DECLARE @old_FirstName nvarchar(50)
	DECLARE @FirstName nvarchar(50)
	DECLARE @old_MiddleName nvarchar(50)
	DECLARE @MiddleName nvarchar(50)
	DECLARE @old_LastName nvarchar(50)
	DECLARE @LastName nvarchar(50)
	DECLARE @old_Suffix nvarchar(10)
	DECLARE @Suffix nvarchar(10)
	DECLARE @old_HasPayroll bit
	DECLARE @HasPayroll bit
	DECLARE @old_JobPositionCode int
	DECLARE @JobPositionCode int
	DECLARE @old_OfficeCode nvarchar(5)
	DECLARE @OfficeCode nvarchar(5)
	DECLARE @old_JobStatus nvarchar(15)
	DECLARE @JobStatus nvarchar(15)
	DECLARE @old_PayType nvarchar(10)
	DECLARE @PayType nvarchar(10)
	DECLARE @old_HireDate datetime
	DECLARE @HireDate datetime
	DECLARE @old_RestDay nvarchar(3)
	DECLARE @RestDay nvarchar(3)
	DECLARE @old_RegularHours double precision
	DECLARE @RegularHours double precision
	DECLARE @old_VacationLeaveBalance double precision
	DECLARE @VacationLeaveBalance double precision
	DECLARE @old_SickLeaveBalance double precision
	DECLARE @SickLeaveBalance double precision
	DECLARE @old_IsActive bit
	DECLARE @IsActive bit
	DECLARE @old_IDNo nvarchar(5)
	DECLARE @IDNo nvarchar(5)
	DECLARE @old_Pin_No nvarchar(8)
	DECLARE @Pin_No nvarchar(8)
	DECLARE @old_IsNonPunching bit
	DECLARE @IsNonPunching bit
	DECLARE @old_ShiftCode nvarchar(2)
	DECLARE @ShiftCode nvarchar(2)
	DECLARE @old_IsFollowSched bit
	DECLARE @IsFollowSched bit
	DECLARE @old_IsAutoOverTime bit
	DECLARE @IsAutoOverTime bit
	DECLARE @old_Day26 nvarchar(2)
	DECLARE @Day26 nvarchar(2)
	DECLARE @old_Day27 nvarchar(2)
	DECLARE @Day27 nvarchar(2)
	DECLARE @old_Day28 nvarchar(2)
	DECLARE @Day28 nvarchar(2)
	DECLARE @old_Day29 nvarchar(2)
	DECLARE @Day29 nvarchar(2)
	DECLARE @old_Day30 nvarchar(2)
	DECLARE @Day30 nvarchar(2)
	DECLARE @old_Day31 nvarchar(2)
	DECLARE @Day31 nvarchar(2)
	DECLARE @old_Day01 nvarchar(2)
	DECLARE @Day01 nvarchar(2)
	DECLARE @old_Day02 nvarchar(2)
	DECLARE @Day02 nvarchar(2)
	DECLARE @old_Day03 nvarchar(2)
	DECLARE @Day03 nvarchar(2)
	DECLARE @old_Day04 nvarchar(2)
	DECLARE @Day04 nvarchar(2)
	DECLARE @old_Day05 nvarchar(2)
	DECLARE @Day05 nvarchar(2)
	DECLARE @old_Day06 nvarchar(2)
	DECLARE @Day06 nvarchar(2)
	DECLARE @old_Day07 nvarchar(2)
	DECLARE @Day07 nvarchar(2)
	DECLARE @old_Day08 nvarchar(2)
	DECLARE @Day08 nvarchar(2)
	DECLARE @old_Day09 nvarchar(2)
	DECLARE @Day09 nvarchar(2)
	DECLARE @old_Day10 nvarchar(2)
	DECLARE @Day10 nvarchar(2)
	DECLARE @old_Day11 nvarchar(2)
	DECLARE @Day11 nvarchar(2)
	DECLARE @old_Day12 nvarchar(2)
	DECLARE @Day12 nvarchar(2)
	DECLARE @old_Day13 nvarchar(2)
	DECLARE @Day13 nvarchar(2)
	DECLARE @old_Day14 nvarchar(2)
	DECLARE @Day14 nvarchar(2)
	DECLARE @old_Day15 nvarchar(2)
	DECLARE @Day15 nvarchar(2)
	DECLARE @old_Day16 nvarchar(2)
	DECLARE @Day16 nvarchar(2)
	DECLARE @old_Day17 nvarchar(2)
	DECLARE @Day17 nvarchar(2)
	DECLARE @old_Day18 nvarchar(2)
	DECLARE @Day18 nvarchar(2)
	DECLARE @old_Day19 nvarchar(2)
	DECLARE @Day19 nvarchar(2)
	DECLARE @old_Day20 nvarchar(2)
	DECLARE @Day20 nvarchar(2)
	DECLARE @old_Day21 nvarchar(2)
	DECLARE @Day21 nvarchar(2)
	DECLARE @old_Day22 nvarchar(2)
	DECLARE @Day22 nvarchar(2)
	DECLARE @old_Day23 nvarchar(2)
	DECLARE @Day23 nvarchar(2)
	DECLARE @old_Day24 nvarchar(2)
	DECLARE @Day24 nvarchar(2)
	DECLARE @old_Day25 nvarchar(2)
	DECLARE @Day25 nvarchar(2)
	DECLARE @old_IsPassOnly bit
	DECLARE @IsPassOnly bit
	DECLARE @old_PersonnelType nvarchar(1)
	DECLARE @PersonnelType nvarchar(1)
	DECLARE @old_IsAllowOverTime double precision
	DECLARE @IsAllowOverTime double precision
	DECLARE @old_BirthDate datetime
	DECLARE @BirthDate datetime
	DECLARE @old_IsRecordTimeEntries bit
	DECLARE @IsRecordTimeEntries bit
	DECLARE @old_BreakTimeAllowed double precision
	DECLARE @BreakTimeAllowed double precision
	DECLARE @old_IsAllowNoTimeIn bit
	DECLARE @IsAllowNoTimeIn bit
	DECLARE @old_IsAllowNoTimeOut bit
	DECLARE @IsAllowNoTimeOut bit
	DECLARE @old_Photo varbinary(max)
	DECLARE @Photo varbinary(max)
	DECLARE @old_DateOut datetime
	DECLARE @DateOut datetime
	DECLARE @old_RFCardNumber nvarchar(16)
	DECLARE @RFCardNumber nvarchar(16)
	DECLARE @old_EnrolledPhoto varbinary(max)
	DECLARE @EnrolledPhoto varbinary(max)
	DECLARE @old_IsEnrolled bit
	DECLARE @IsEnrolled bit
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@EmployeeId,
		@old_IdentityId,
		@IdentityId,
		@old_EmployeeName,
		@EmployeeName,
		@old_FirstName,
		@FirstName,
		@old_MiddleName,
		@MiddleName,
		@old_LastName,
		@LastName,
		@old_Suffix,
		@Suffix,
		@old_HasPayroll,
		@HasPayroll,
		@old_JobPositionCode,
		@JobPositionCode,
		@old_OfficeCode,
		@OfficeCode,
		@old_JobStatus,
		@JobStatus,
		@old_PayType,
		@PayType,
		@old_HireDate,
		@HireDate,
		@old_RestDay,
		@RestDay,
		@old_RegularHours,
		@RegularHours,
		@old_VacationLeaveBalance,
		@VacationLeaveBalance,
		@old_SickLeaveBalance,
		@SickLeaveBalance,
		@old_IsActive,
		@IsActive,
		@old_IDNo,
		@IDNo,
		@old_Pin_No,
		@Pin_No,
		@old_IsNonPunching,
		@IsNonPunching,
		@old_ShiftCode,
		@ShiftCode,
		@old_IsFollowSched,
		@IsFollowSched,
		@old_IsAutoOverTime,
		@IsAutoOverTime,
		@old_Day26,
		@Day26,
		@old_Day27,
		@Day27,
		@old_Day28,
		@Day28,
		@old_Day29,
		@Day29,
		@old_Day30,
		@Day30,
		@old_Day31,
		@Day31,
		@old_Day01,
		@Day01,
		@old_Day02,
		@Day02,
		@old_Day03,
		@Day03,
		@old_Day04,
		@Day04,
		@old_Day05,
		@Day05,
		@old_Day06,
		@Day06,
		@old_Day07,
		@Day07,
		@old_Day08,
		@Day08,
		@old_Day09,
		@Day09,
		@old_Day10,
		@Day10,
		@old_Day11,
		@Day11,
		@old_Day12,
		@Day12,
		@old_Day13,
		@Day13,
		@old_Day14,
		@Day14,
		@old_Day15,
		@Day15,
		@old_Day16,
		@Day16,
		@old_Day17,
		@Day17,
		@old_Day18,
		@Day18,
		@old_Day19,
		@Day19,
		@old_Day20,
		@Day20,
		@old_Day21,
		@Day21,
		@old_Day22,
		@Day22,
		@old_Day23,
		@Day23,
		@old_Day24,
		@Day24,
		@old_Day25,
		@Day25,
		@old_IsPassOnly,
		@IsPassOnly,
		@old_PersonnelType,
		@PersonnelType,
		@old_IsAllowOverTime,
		@IsAllowOverTime,
		@old_BirthDate,
		@BirthDate,
		@old_IsRecordTimeEntries,
		@IsRecordTimeEntries,
		@old_BreakTimeAllowed,
		@BreakTimeAllowed,
		@old_IsAllowNoTimeIn,
		@IsAllowNoTimeIn,
		@old_IsAllowNoTimeOut,
		@IsAllowNoTimeOut,
		@old_Photo,
		@Photo,
		@old_DateOut,
		@DateOut,
		@old_RFCardNumber,
		@RFCardNumber,
		@old_EnrolledPhoto,
		@EnrolledPhoto,
		@old_IsEnrolled,
		@IsEnrolled,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Employee_xpoView_update]
			@EmployeeId,
			@old_IdentityId,
			@IdentityId,
			@old_EmployeeName,
			@EmployeeName,
			@old_FirstName,
			@FirstName,
			@old_MiddleName,
			@MiddleName,
			@old_LastName,
			@LastName,
			@old_Suffix,
			@Suffix,
			@old_HasPayroll,
			@HasPayroll,
			@old_JobPositionCode,
			@JobPositionCode,
			@old_OfficeCode,
			@OfficeCode,
			@old_JobStatus,
			@JobStatus,
			@old_PayType,
			@PayType,
			@old_HireDate,
			@HireDate,
			@old_RestDay,
			@RestDay,
			@old_RegularHours,
			@RegularHours,
			@old_VacationLeaveBalance,
			@VacationLeaveBalance,
			@old_SickLeaveBalance,
			@SickLeaveBalance,
			@old_IsActive,
			@IsActive,
			@old_IDNo,
			@IDNo,
			@old_Pin_No,
			@Pin_No,
			@old_IsNonPunching,
			@IsNonPunching,
			@old_ShiftCode,
			@ShiftCode,
			@old_IsFollowSched,
			@IsFollowSched,
			@old_IsAutoOverTime,
			@IsAutoOverTime,
			@old_Day26,
			@Day26,
			@old_Day27,
			@Day27,
			@old_Day28,
			@Day28,
			@old_Day29,
			@Day29,
			@old_Day30,
			@Day30,
			@old_Day31,
			@Day31,
			@old_Day01,
			@Day01,
			@old_Day02,
			@Day02,
			@old_Day03,
			@Day03,
			@old_Day04,
			@Day04,
			@old_Day05,
			@Day05,
			@old_Day06,
			@Day06,
			@old_Day07,
			@Day07,
			@old_Day08,
			@Day08,
			@old_Day09,
			@Day09,
			@old_Day10,
			@Day10,
			@old_Day11,
			@Day11,
			@old_Day12,
			@Day12,
			@old_Day13,
			@Day13,
			@old_Day14,
			@Day14,
			@old_Day15,
			@Day15,
			@old_Day16,
			@Day16,
			@old_Day17,
			@Day17,
			@old_Day18,
			@Day18,
			@old_Day19,
			@Day19,
			@old_Day20,
			@Day20,
			@old_Day21,
			@Day21,
			@old_Day22,
			@Day22,
			@old_Day23,
			@Day23,
			@old_Day24,
			@Day24,
			@old_Day25,
			@Day25,
			@old_IsPassOnly,
			@IsPassOnly,
			@old_PersonnelType,
			@PersonnelType,
			@old_IsAllowOverTime,
			@IsAllowOverTime,
			@old_BirthDate,
			@BirthDate,
			@old_IsRecordTimeEntries,
			@IsRecordTimeEntries,
			@old_BreakTimeAllowed,
			@BreakTimeAllowed,
			@old_IsAllowNoTimeIn,
			@IsAllowNoTimeIn,
			@old_IsAllowNoTimeOut,
			@IsAllowNoTimeOut,
			@old_Photo,
			@Photo,
			@old_DateOut,
			@DateOut,
			@old_RFCardNumber,
			@RFCardNumber,
			@old_EnrolledPhoto,
			@EnrolledPhoto,
			@old_IsEnrolled,
			@IsEnrolled,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@EmployeeId,
			@old_IdentityId,
			@IdentityId,
			@old_EmployeeName,
			@EmployeeName,
			@old_FirstName,
			@FirstName,
			@old_MiddleName,
			@MiddleName,
			@old_LastName,
			@LastName,
			@old_Suffix,
			@Suffix,
			@old_HasPayroll,
			@HasPayroll,
			@old_JobPositionCode,
			@JobPositionCode,
			@old_OfficeCode,
			@OfficeCode,
			@old_JobStatus,
			@JobStatus,
			@old_PayType,
			@PayType,
			@old_HireDate,
			@HireDate,
			@old_RestDay,
			@RestDay,
			@old_RegularHours,
			@RegularHours,
			@old_VacationLeaveBalance,
			@VacationLeaveBalance,
			@old_SickLeaveBalance,
			@SickLeaveBalance,
			@old_IsActive,
			@IsActive,
			@old_IDNo,
			@IDNo,
			@old_Pin_No,
			@Pin_No,
			@old_IsNonPunching,
			@IsNonPunching,
			@old_ShiftCode,
			@ShiftCode,
			@old_IsFollowSched,
			@IsFollowSched,
			@old_IsAutoOverTime,
			@IsAutoOverTime,
			@old_Day26,
			@Day26,
			@old_Day27,
			@Day27,
			@old_Day28,
			@Day28,
			@old_Day29,
			@Day29,
			@old_Day30,
			@Day30,
			@old_Day31,
			@Day31,
			@old_Day01,
			@Day01,
			@old_Day02,
			@Day02,
			@old_Day03,
			@Day03,
			@old_Day04,
			@Day04,
			@old_Day05,
			@Day05,
			@old_Day06,
			@Day06,
			@old_Day07,
			@Day07,
			@old_Day08,
			@Day08,
			@old_Day09,
			@Day09,
			@old_Day10,
			@Day10,
			@old_Day11,
			@Day11,
			@old_Day12,
			@Day12,
			@old_Day13,
			@Day13,
			@old_Day14,
			@Day14,
			@old_Day15,
			@Day15,
			@old_Day16,
			@Day16,
			@old_Day17,
			@Day17,
			@old_Day18,
			@Day18,
			@old_Day19,
			@Day19,
			@old_Day20,
			@Day20,
			@old_Day21,
			@Day21,
			@old_Day22,
			@Day22,
			@old_Day23,
			@Day23,
			@old_Day24,
			@Day24,
			@old_Day25,
			@Day25,
			@old_IsPassOnly,
			@IsPassOnly,
			@old_PersonnelType,
			@PersonnelType,
			@old_IsAllowOverTime,
			@IsAllowOverTime,
			@old_BirthDate,
			@BirthDate,
			@old_IsRecordTimeEntries,
			@IsRecordTimeEntries,
			@old_BreakTimeAllowed,
			@BreakTimeAllowed,
			@old_IsAllowNoTimeIn,
			@IsAllowNoTimeIn,
			@old_IsAllowNoTimeOut,
			@IsAllowNoTimeOut,
			@old_Photo,
			@Photo,
			@old_DateOut,
			@DateOut,
			@old_RFCardNumber,
			@RFCardNumber,
			@old_EnrolledPhoto,
			@EnrolledPhoto,
			@old_IsEnrolled,
			@IsEnrolled,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_Employee_xpoView_delete]
ON [Employee_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[IdentityId],
			[EmployeeId],
			[EmployeeName],
			[FirstName],
			[MiddleName],
			[LastName],
			[Suffix],
			[HasPayroll],
			[JobPositionCode],
			[OfficeCode],
			[JobStatus],
			[PayType],
			[HireDate],
			[RestDay],
			[RegularHours],
			[VacationLeaveBalance],
			[SickLeaveBalance],
			[IsActive],
			[IDNo],
			[Pin_No],
			[IsNonPunching],
			[ShiftCode],
			[IsFollowSched],
			[IsAutoOverTime],
			[Day26],
			[Day27],
			[Day28],
			[Day29],
			[Day30],
			[Day31],
			[Day01],
			[Day02],
			[Day03],
			[Day04],
			[Day05],
			[Day06],
			[Day07],
			[Day08],
			[Day09],
			[Day10],
			[Day11],
			[Day12],
			[Day13],
			[Day14],
			[Day15],
			[Day16],
			[Day17],
			[Day18],
			[Day19],
			[Day20],
			[Day21],
			[Day22],
			[Day23],
			[Day24],
			[Day25],
			[IsPassOnly],
			[PersonnelType],
			[IsAllowOverTime],
			[BirthDate],
			[IsRecordTimeEntries],
			[BreakTimeAllowed],
			[IsAllowNoTimeIn],
			[IsAllowNoTimeOut],
			[Photo],
			[DateOut],
			[RFCardNumber],
			[EnrolledPhoto],
			[IsEnrolled],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @IdentityId int
	DECLARE @EmployeeId int
	DECLARE @EmployeeName nvarchar(100)
	DECLARE @FirstName nvarchar(50)
	DECLARE @MiddleName nvarchar(50)
	DECLARE @LastName nvarchar(50)
	DECLARE @Suffix nvarchar(10)
	DECLARE @HasPayroll bit
	DECLARE @JobPositionCode int
	DECLARE @OfficeCode nvarchar(5)
	DECLARE @JobStatus nvarchar(15)
	DECLARE @PayType nvarchar(10)
	DECLARE @HireDate datetime
	DECLARE @RestDay nvarchar(3)
	DECLARE @RegularHours double precision
	DECLARE @VacationLeaveBalance double precision
	DECLARE @SickLeaveBalance double precision
	DECLARE @IsActive bit
	DECLARE @IDNo nvarchar(5)
	DECLARE @Pin_No nvarchar(8)
	DECLARE @IsNonPunching bit
	DECLARE @ShiftCode nvarchar(2)
	DECLARE @IsFollowSched bit
	DECLARE @IsAutoOverTime bit
	DECLARE @Day26 nvarchar(2)
	DECLARE @Day27 nvarchar(2)
	DECLARE @Day28 nvarchar(2)
	DECLARE @Day29 nvarchar(2)
	DECLARE @Day30 nvarchar(2)
	DECLARE @Day31 nvarchar(2)
	DECLARE @Day01 nvarchar(2)
	DECLARE @Day02 nvarchar(2)
	DECLARE @Day03 nvarchar(2)
	DECLARE @Day04 nvarchar(2)
	DECLARE @Day05 nvarchar(2)
	DECLARE @Day06 nvarchar(2)
	DECLARE @Day07 nvarchar(2)
	DECLARE @Day08 nvarchar(2)
	DECLARE @Day09 nvarchar(2)
	DECLARE @Day10 nvarchar(2)
	DECLARE @Day11 nvarchar(2)
	DECLARE @Day12 nvarchar(2)
	DECLARE @Day13 nvarchar(2)
	DECLARE @Day14 nvarchar(2)
	DECLARE @Day15 nvarchar(2)
	DECLARE @Day16 nvarchar(2)
	DECLARE @Day17 nvarchar(2)
	DECLARE @Day18 nvarchar(2)
	DECLARE @Day19 nvarchar(2)
	DECLARE @Day20 nvarchar(2)
	DECLARE @Day21 nvarchar(2)
	DECLARE @Day22 nvarchar(2)
	DECLARE @Day23 nvarchar(2)
	DECLARE @Day24 nvarchar(2)
	DECLARE @Day25 nvarchar(2)
	DECLARE @IsPassOnly bit
	DECLARE @PersonnelType nvarchar(1)
	DECLARE @IsAllowOverTime double precision
	DECLARE @BirthDate datetime
	DECLARE @IsRecordTimeEntries bit
	DECLARE @BreakTimeAllowed double precision
	DECLARE @IsAllowNoTimeIn bit
	DECLARE @IsAllowNoTimeOut bit
	DECLARE @Photo varbinary(max)
	DECLARE @DateOut datetime
	DECLARE @RFCardNumber nvarchar(16)
	DECLARE @EnrolledPhoto varbinary(max)
	DECLARE @IsEnrolled bit
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@IdentityId,
		@EmployeeId,
		@EmployeeName,
		@FirstName,
		@MiddleName,
		@LastName,
		@Suffix,
		@HasPayroll,
		@JobPositionCode,
		@OfficeCode,
		@JobStatus,
		@PayType,
		@HireDate,
		@RestDay,
		@RegularHours,
		@VacationLeaveBalance,
		@SickLeaveBalance,
		@IsActive,
		@IDNo,
		@Pin_No,
		@IsNonPunching,
		@ShiftCode,
		@IsFollowSched,
		@IsAutoOverTime,
		@Day26,
		@Day27,
		@Day28,
		@Day29,
		@Day30,
		@Day31,
		@Day01,
		@Day02,
		@Day03,
		@Day04,
		@Day05,
		@Day06,
		@Day07,
		@Day08,
		@Day09,
		@Day10,
		@Day11,
		@Day12,
		@Day13,
		@Day14,
		@Day15,
		@Day16,
		@Day17,
		@Day18,
		@Day19,
		@Day20,
		@Day21,
		@Day22,
		@Day23,
		@Day24,
		@Day25,
		@IsPassOnly,
		@PersonnelType,
		@IsAllowOverTime,
		@BirthDate,
		@IsRecordTimeEntries,
		@BreakTimeAllowed,
		@IsAllowNoTimeIn,
		@IsAllowNoTimeOut,
		@Photo,
		@DateOut,
		@RFCardNumber,
		@EnrolledPhoto,
		@IsEnrolled,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Employee_xpoView_delete]
			@EmployeeId,
			@IdentityId,
			@EmployeeName,
			@FirstName,
			@MiddleName,
			@LastName,
			@Suffix,
			@HasPayroll,
			@JobPositionCode,
			@OfficeCode,
			@JobStatus,
			@PayType,
			@HireDate,
			@RestDay,
			@RegularHours,
			@VacationLeaveBalance,
			@SickLeaveBalance,
			@IsActive,
			@IDNo,
			@Pin_No,
			@IsNonPunching,
			@ShiftCode,
			@IsFollowSched,
			@IsAutoOverTime,
			@Day26,
			@Day27,
			@Day28,
			@Day29,
			@Day30,
			@Day31,
			@Day01,
			@Day02,
			@Day03,
			@Day04,
			@Day05,
			@Day06,
			@Day07,
			@Day08,
			@Day09,
			@Day10,
			@Day11,
			@Day12,
			@Day13,
			@Day14,
			@Day15,
			@Day16,
			@Day17,
			@Day18,
			@Day19,
			@Day20,
			@Day21,
			@Day22,
			@Day23,
			@Day24,
			@Day25,
			@IsPassOnly,
			@PersonnelType,
			@IsAllowOverTime,
			@BirthDate,
			@IsRecordTimeEntries,
			@BreakTimeAllowed,
			@IsAllowNoTimeIn,
			@IsAllowNoTimeOut,
			@Photo,
			@DateOut,
			@RFCardNumber,
			@EnrolledPhoto,
			@IsEnrolled,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@IdentityId,
			@EmployeeId,
			@EmployeeName,
			@FirstName,
			@MiddleName,
			@LastName,
			@Suffix,
			@HasPayroll,
			@JobPositionCode,
			@OfficeCode,
			@JobStatus,
			@PayType,
			@HireDate,
			@RestDay,
			@RegularHours,
			@VacationLeaveBalance,
			@SickLeaveBalance,
			@IsActive,
			@IDNo,
			@Pin_No,
			@IsNonPunching,
			@ShiftCode,
			@IsFollowSched,
			@IsAutoOverTime,
			@Day26,
			@Day27,
			@Day28,
			@Day29,
			@Day30,
			@Day31,
			@Day01,
			@Day02,
			@Day03,
			@Day04,
			@Day05,
			@Day06,
			@Day07,
			@Day08,
			@Day09,
			@Day10,
			@Day11,
			@Day12,
			@Day13,
			@Day14,
			@Day15,
			@Day16,
			@Day17,
			@Day18,
			@Day19,
			@Day20,
			@Day21,
			@Day22,
			@Day23,
			@Day24,
			@Day25,
			@IsPassOnly,
			@PersonnelType,
			@IsAllowOverTime,
			@BirthDate,
			@IsRecordTimeEntries,
			@BreakTimeAllowed,
			@IsAllowNoTimeIn,
			@IsAllowNoTimeOut,
			@Photo,
			@DateOut,
			@RFCardNumber,
			@EnrolledPhoto,
			@IsEnrolled,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [JobPosition_xpoView] AS
	SELECT
		[JobPositionCode],
		[JobPositionDescription],
		[GenericPosition],
		[DailyRate],
		[MonthlyRate],
		[ExtraHazardPayRate],
		[OptimisticLockField],
		[GCRecord]
	FROM [JobPosition]
GO
CREATE PROCEDURE [sp_JobPosition_xpoView_insert]
	@JobPositionCode int,
	@JobPositionDescription nvarchar(50),
	@GenericPosition nvarchar(50),
	@DailyRate money,
	@MonthlyRate money,
	@ExtraHazardPayRate money,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [JobPosition](
			[JobPositionCode],
			[JobPositionDescription],
			[GenericPosition],
			[DailyRate],
			[MonthlyRate],
			[ExtraHazardPayRate],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@JobPositionCode,
			@JobPositionDescription,
			@GenericPosition,
			@DailyRate,
			@MonthlyRate,
			@ExtraHazardPayRate,
			@OptimisticLockField,
			@GCRecord
		);
	END TRY
	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(4000);
		DECLARE @ErrorSeverity INT;
		DECLARE @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(),
			@ErrorSeverity = ERROR_SEVERITY(),
			@ErrorState = ERROR_STATE();
		RAISERROR(
			@ErrorMessage,
			@ErrorSeverity,
			@ErrorState
		);
	END CATCH
END
GO
CREATE PROCEDURE [sp_JobPosition_xpoView_update]
	@JobPositionCode int,
	@old_JobPositionDescription nvarchar(50),
	@JobPositionDescription nvarchar(50),
	@old_GenericPosition nvarchar(50),
	@GenericPosition nvarchar(50),
	@old_DailyRate money,
	@DailyRate money,
	@old_MonthlyRate money,
	@MonthlyRate money,
	@old_ExtraHazardPayRate money,
	@ExtraHazardPayRate money,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [JobPosition] SET
		[JobPositionDescription]=@JobPositionDescription,
		[GenericPosition]=@GenericPosition,
		[DailyRate]=@DailyRate,
		[MonthlyRate]=@MonthlyRate,
		[ExtraHazardPayRate]=@ExtraHazardPayRate,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[JobPositionCode] = @JobPositionCode
GO
CREATE PROCEDURE [sp_JobPosition_xpoView_delete]
	@JobPositionCode int,
	@old_JobPositionDescription nvarchar(50),
	@old_GenericPosition nvarchar(50),
	@old_DailyRate money,
	@old_MonthlyRate money,
	@old_ExtraHazardPayRate money,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [JobPosition] WHERE
		[JobPositionCode] = @JobPositionCode
GO
CREATE TRIGGER [t_JobPosition_xpoView_insert]
ON [JobPosition_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[JobPositionCode],
			[JobPositionDescription],
			[GenericPosition],
			[DailyRate],
			[MonthlyRate],
			[ExtraHazardPayRate],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @JobPositionCode int
	DECLARE @JobPositionDescription nvarchar(50)
	DECLARE @GenericPosition nvarchar(50)
	DECLARE @DailyRate money
	DECLARE @MonthlyRate money
	DECLARE @ExtraHazardPayRate money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@JobPositionCode,
		@JobPositionDescription,
		@GenericPosition,
		@DailyRate,
		@MonthlyRate,
		@ExtraHazardPayRate,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_JobPosition_xpoView_insert]
			@JobPositionCode,
			@JobPositionDescription,
			@GenericPosition,
			@DailyRate,
			@MonthlyRate,
			@ExtraHazardPayRate,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@JobPositionCode,
			@JobPositionDescription,
			@GenericPosition,
			@DailyRate,
			@MonthlyRate,
			@ExtraHazardPayRate,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_JobPosition_xpoView_update]
ON [JobPosition_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[JobPositionCode],
			d.[JobPositionDescription] as [old_JobPositionDescription],
			i.[JobPositionDescription],
			d.[GenericPosition] as [old_GenericPosition],
			i.[GenericPosition],
			d.[DailyRate] as [old_DailyRate],
			i.[DailyRate],
			d.[MonthlyRate] as [old_MonthlyRate],
			i.[MonthlyRate],
			d.[ExtraHazardPayRate] as [old_ExtraHazardPayRate],
			i.[ExtraHazardPayRate],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[JobPositionCode] = d.[JobPositionCode]
	OPEN @cur
	DECLARE @JobPositionCode int
	DECLARE @old_JobPositionDescription nvarchar(50)
	DECLARE @JobPositionDescription nvarchar(50)
	DECLARE @old_GenericPosition nvarchar(50)
	DECLARE @GenericPosition nvarchar(50)
	DECLARE @old_DailyRate money
	DECLARE @DailyRate money
	DECLARE @old_MonthlyRate money
	DECLARE @MonthlyRate money
	DECLARE @old_ExtraHazardPayRate money
	DECLARE @ExtraHazardPayRate money
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@JobPositionCode,
		@old_JobPositionDescription,
		@JobPositionDescription,
		@old_GenericPosition,
		@GenericPosition,
		@old_DailyRate,
		@DailyRate,
		@old_MonthlyRate,
		@MonthlyRate,
		@old_ExtraHazardPayRate,
		@ExtraHazardPayRate,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_JobPosition_xpoView_update]
			@JobPositionCode,
			@old_JobPositionDescription,
			@JobPositionDescription,
			@old_GenericPosition,
			@GenericPosition,
			@old_DailyRate,
			@DailyRate,
			@old_MonthlyRate,
			@MonthlyRate,
			@old_ExtraHazardPayRate,
			@ExtraHazardPayRate,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@JobPositionCode,
			@old_JobPositionDescription,
			@JobPositionDescription,
			@old_GenericPosition,
			@GenericPosition,
			@old_DailyRate,
			@DailyRate,
			@old_MonthlyRate,
			@MonthlyRate,
			@old_ExtraHazardPayRate,
			@ExtraHazardPayRate,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_JobPosition_xpoView_delete]
ON [JobPosition_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[JobPositionCode],
			[JobPositionDescription],
			[GenericPosition],
			[DailyRate],
			[MonthlyRate],
			[ExtraHazardPayRate],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @JobPositionCode int
	DECLARE @JobPositionDescription nvarchar(50)
	DECLARE @GenericPosition nvarchar(50)
	DECLARE @DailyRate money
	DECLARE @MonthlyRate money
	DECLARE @ExtraHazardPayRate money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@JobPositionCode,
		@JobPositionDescription,
		@GenericPosition,
		@DailyRate,
		@MonthlyRate,
		@ExtraHazardPayRate,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_JobPosition_xpoView_delete]
			@JobPositionCode,
			@JobPositionDescription,
			@GenericPosition,
			@DailyRate,
			@MonthlyRate,
			@ExtraHazardPayRate,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@JobPositionCode,
			@JobPositionDescription,
			@GenericPosition,
			@DailyRate,
			@MonthlyRate,
			@ExtraHazardPayRate,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [Machine_xpoView] AS
	SELECT
		[Machine_Id],
		[ConnectionType],
		[IP_Address],
		[MAC_Address],
		[TCP_PortNumber],
		[SerialPortNumber],
		[BaudRate],
		[Location],
		[LastAccess],
		[LastUser_ID],
		[LastTimeLog],
		[HandleNumber],
		[Status],
		[SDK],
		[DeviceUniqueID],
		[IsUseDHCP],
		[SubNetMask],
		[GatewayIP_Address],
		[ServerIP_Address],
		[ServerPortNumber],
		[EventOutType],
		[StatusCode],
		[DeviceUsage],
		[OptimisticLockField],
		[GCRecord]
	FROM [Machine]
GO
CREATE PROCEDURE [sp_Machine_xpoView_insert]
	@Machine_Id int,
	@ConnectionType nvarchar(10),
	@IP_Address nvarchar(15),
	@MAC_Address nvarchar(17),
	@TCP_PortNumber int,
	@SerialPortNumber int,
	@BaudRate int,
	@Location nvarchar(50),
	@LastAccess datetime,
	@LastUser_ID int,
	@LastTimeLog datetime,
	@HandleNumber int,
	@Status bit,
	@SDK nvarchar(100),
	@DeviceUniqueID nvarchar(16),
	@IsUseDHCP bit,
	@SubNetMask nvarchar(100),
	@GatewayIP_Address nvarchar(100),
	@ServerIP_Address nvarchar(100),
	@ServerPortNumber int,
	@EventOutType int,
	@StatusCode int,
	@DeviceUsage nvarchar(20),
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [Machine](
			[Machine_Id],
			[ConnectionType],
			[IP_Address],
			[MAC_Address],
			[TCP_PortNumber],
			[SerialPortNumber],
			[BaudRate],
			[Location],
			[LastAccess],
			[LastUser_ID],
			[LastTimeLog],
			[HandleNumber],
			[Status],
			[SDK],
			[DeviceUniqueID],
			[IsUseDHCP],
			[SubNetMask],
			[GatewayIP_Address],
			[ServerIP_Address],
			[ServerPortNumber],
			[EventOutType],
			[StatusCode],
			[DeviceUsage],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@Machine_Id,
			@ConnectionType,
			@IP_Address,
			@MAC_Address,
			@TCP_PortNumber,
			@SerialPortNumber,
			@BaudRate,
			@Location,
			@LastAccess,
			@LastUser_ID,
			@LastTimeLog,
			@HandleNumber,
			@Status,
			@SDK,
			@DeviceUniqueID,
			@IsUseDHCP,
			@SubNetMask,
			@GatewayIP_Address,
			@ServerIP_Address,
			@ServerPortNumber,
			@EventOutType,
			@StatusCode,
			@DeviceUsage,
			@OptimisticLockField,
			@GCRecord
		);
	END TRY
	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(4000);
		DECLARE @ErrorSeverity INT;
		DECLARE @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(),
			@ErrorSeverity = ERROR_SEVERITY(),
			@ErrorState = ERROR_STATE();
		RAISERROR(
			@ErrorMessage,
			@ErrorSeverity,
			@ErrorState
		);
	END CATCH
END
GO
CREATE PROCEDURE [sp_Machine_xpoView_update]
	@Machine_Id int,
	@old_ConnectionType nvarchar(10),
	@ConnectionType nvarchar(10),
	@old_IP_Address nvarchar(15),
	@IP_Address nvarchar(15),
	@old_MAC_Address nvarchar(17),
	@MAC_Address nvarchar(17),
	@old_TCP_PortNumber int,
	@TCP_PortNumber int,
	@old_SerialPortNumber int,
	@SerialPortNumber int,
	@old_BaudRate int,
	@BaudRate int,
	@old_Location nvarchar(50),
	@Location nvarchar(50),
	@old_LastAccess datetime,
	@LastAccess datetime,
	@old_LastUser_ID int,
	@LastUser_ID int,
	@old_LastTimeLog datetime,
	@LastTimeLog datetime,
	@old_HandleNumber int,
	@HandleNumber int,
	@old_Status bit,
	@Status bit,
	@old_SDK nvarchar(100),
	@SDK nvarchar(100),
	@old_DeviceUniqueID nvarchar(16),
	@DeviceUniqueID nvarchar(16),
	@old_IsUseDHCP bit,
	@IsUseDHCP bit,
	@old_SubNetMask nvarchar(100),
	@SubNetMask nvarchar(100),
	@old_GatewayIP_Address nvarchar(100),
	@GatewayIP_Address nvarchar(100),
	@old_ServerIP_Address nvarchar(100),
	@ServerIP_Address nvarchar(100),
	@old_ServerPortNumber int,
	@ServerPortNumber int,
	@old_EventOutType int,
	@EventOutType int,
	@old_StatusCode int,
	@StatusCode int,
	@old_DeviceUsage nvarchar(20),
	@DeviceUsage nvarchar(20),
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [Machine] SET
		[ConnectionType]=@ConnectionType,
		[IP_Address]=@IP_Address,
		[MAC_Address]=@MAC_Address,
		[TCP_PortNumber]=@TCP_PortNumber,
		[SerialPortNumber]=@SerialPortNumber,
		[BaudRate]=@BaudRate,
		[Location]=@Location,
		[LastAccess]=@LastAccess,
		[LastUser_ID]=@LastUser_ID,
		[LastTimeLog]=@LastTimeLog,
		[HandleNumber]=@HandleNumber,
		[Status]=@Status,
		[SDK]=@SDK,
		[DeviceUniqueID]=@DeviceUniqueID,
		[IsUseDHCP]=@IsUseDHCP,
		[SubNetMask]=@SubNetMask,
		[GatewayIP_Address]=@GatewayIP_Address,
		[ServerIP_Address]=@ServerIP_Address,
		[ServerPortNumber]=@ServerPortNumber,
		[EventOutType]=@EventOutType,
		[StatusCode]=@StatusCode,
		[DeviceUsage]=@DeviceUsage,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[Machine_Id] = @Machine_Id
GO
CREATE PROCEDURE [sp_Machine_xpoView_delete]
	@Machine_Id int,
	@old_ConnectionType nvarchar(10),
	@old_IP_Address nvarchar(15),
	@old_MAC_Address nvarchar(17),
	@old_TCP_PortNumber int,
	@old_SerialPortNumber int,
	@old_BaudRate int,
	@old_Location nvarchar(50),
	@old_LastAccess datetime,
	@old_LastUser_ID int,
	@old_LastTimeLog datetime,
	@old_HandleNumber int,
	@old_Status bit,
	@old_SDK nvarchar(100),
	@old_DeviceUniqueID nvarchar(16),
	@old_IsUseDHCP bit,
	@old_SubNetMask nvarchar(100),
	@old_GatewayIP_Address nvarchar(100),
	@old_ServerIP_Address nvarchar(100),
	@old_ServerPortNumber int,
	@old_EventOutType int,
	@old_StatusCode int,
	@old_DeviceUsage nvarchar(20),
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [Machine] WHERE
		[Machine_Id] = @Machine_Id
GO
CREATE TRIGGER [t_Machine_xpoView_insert]
ON [Machine_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[Machine_Id],
			[ConnectionType],
			[IP_Address],
			[MAC_Address],
			[TCP_PortNumber],
			[SerialPortNumber],
			[BaudRate],
			[Location],
			[LastAccess],
			[LastUser_ID],
			[LastTimeLog],
			[HandleNumber],
			[Status],
			[SDK],
			[DeviceUniqueID],
			[IsUseDHCP],
			[SubNetMask],
			[GatewayIP_Address],
			[ServerIP_Address],
			[ServerPortNumber],
			[EventOutType],
			[StatusCode],
			[DeviceUsage],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @Machine_Id int
	DECLARE @ConnectionType nvarchar(10)
	DECLARE @IP_Address nvarchar(15)
	DECLARE @MAC_Address nvarchar(17)
	DECLARE @TCP_PortNumber int
	DECLARE @SerialPortNumber int
	DECLARE @BaudRate int
	DECLARE @Location nvarchar(50)
	DECLARE @LastAccess datetime
	DECLARE @LastUser_ID int
	DECLARE @LastTimeLog datetime
	DECLARE @HandleNumber int
	DECLARE @Status bit
	DECLARE @SDK nvarchar(100)
	DECLARE @DeviceUniqueID nvarchar(16)
	DECLARE @IsUseDHCP bit
	DECLARE @SubNetMask nvarchar(100)
	DECLARE @GatewayIP_Address nvarchar(100)
	DECLARE @ServerIP_Address nvarchar(100)
	DECLARE @ServerPortNumber int
	DECLARE @EventOutType int
	DECLARE @StatusCode int
	DECLARE @DeviceUsage nvarchar(20)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Machine_Id,
		@ConnectionType,
		@IP_Address,
		@MAC_Address,
		@TCP_PortNumber,
		@SerialPortNumber,
		@BaudRate,
		@Location,
		@LastAccess,
		@LastUser_ID,
		@LastTimeLog,
		@HandleNumber,
		@Status,
		@SDK,
		@DeviceUniqueID,
		@IsUseDHCP,
		@SubNetMask,
		@GatewayIP_Address,
		@ServerIP_Address,
		@ServerPortNumber,
		@EventOutType,
		@StatusCode,
		@DeviceUsage,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Machine_xpoView_insert]
			@Machine_Id,
			@ConnectionType,
			@IP_Address,
			@MAC_Address,
			@TCP_PortNumber,
			@SerialPortNumber,
			@BaudRate,
			@Location,
			@LastAccess,
			@LastUser_ID,
			@LastTimeLog,
			@HandleNumber,
			@Status,
			@SDK,
			@DeviceUniqueID,
			@IsUseDHCP,
			@SubNetMask,
			@GatewayIP_Address,
			@ServerIP_Address,
			@ServerPortNumber,
			@EventOutType,
			@StatusCode,
			@DeviceUsage,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Machine_Id,
			@ConnectionType,
			@IP_Address,
			@MAC_Address,
			@TCP_PortNumber,
			@SerialPortNumber,
			@BaudRate,
			@Location,
			@LastAccess,
			@LastUser_ID,
			@LastTimeLog,
			@HandleNumber,
			@Status,
			@SDK,
			@DeviceUniqueID,
			@IsUseDHCP,
			@SubNetMask,
			@GatewayIP_Address,
			@ServerIP_Address,
			@ServerPortNumber,
			@EventOutType,
			@StatusCode,
			@DeviceUsage,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_Machine_xpoView_update]
ON [Machine_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[Machine_Id],
			d.[ConnectionType] as [old_ConnectionType],
			i.[ConnectionType],
			d.[IP_Address] as [old_IP_Address],
			i.[IP_Address],
			d.[MAC_Address] as [old_MAC_Address],
			i.[MAC_Address],
			d.[TCP_PortNumber] as [old_TCP_PortNumber],
			i.[TCP_PortNumber],
			d.[SerialPortNumber] as [old_SerialPortNumber],
			i.[SerialPortNumber],
			d.[BaudRate] as [old_BaudRate],
			i.[BaudRate],
			d.[Location] as [old_Location],
			i.[Location],
			d.[LastAccess] as [old_LastAccess],
			i.[LastAccess],
			d.[LastUser_ID] as [old_LastUser_ID],
			i.[LastUser_ID],
			d.[LastTimeLog] as [old_LastTimeLog],
			i.[LastTimeLog],
			d.[HandleNumber] as [old_HandleNumber],
			i.[HandleNumber],
			d.[Status] as [old_Status],
			i.[Status],
			d.[SDK] as [old_SDK],
			i.[SDK],
			d.[DeviceUniqueID] as [old_DeviceUniqueID],
			i.[DeviceUniqueID],
			d.[IsUseDHCP] as [old_IsUseDHCP],
			i.[IsUseDHCP],
			d.[SubNetMask] as [old_SubNetMask],
			i.[SubNetMask],
			d.[GatewayIP_Address] as [old_GatewayIP_Address],
			i.[GatewayIP_Address],
			d.[ServerIP_Address] as [old_ServerIP_Address],
			i.[ServerIP_Address],
			d.[ServerPortNumber] as [old_ServerPortNumber],
			i.[ServerPortNumber],
			d.[EventOutType] as [old_EventOutType],
			i.[EventOutType],
			d.[StatusCode] as [old_StatusCode],
			i.[StatusCode],
			d.[DeviceUsage] as [old_DeviceUsage],
			i.[DeviceUsage],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[Machine_Id] = d.[Machine_Id]
	OPEN @cur
	DECLARE @Machine_Id int
	DECLARE @old_ConnectionType nvarchar(10)
	DECLARE @ConnectionType nvarchar(10)
	DECLARE @old_IP_Address nvarchar(15)
	DECLARE @IP_Address nvarchar(15)
	DECLARE @old_MAC_Address nvarchar(17)
	DECLARE @MAC_Address nvarchar(17)
	DECLARE @old_TCP_PortNumber int
	DECLARE @TCP_PortNumber int
	DECLARE @old_SerialPortNumber int
	DECLARE @SerialPortNumber int
	DECLARE @old_BaudRate int
	DECLARE @BaudRate int
	DECLARE @old_Location nvarchar(50)
	DECLARE @Location nvarchar(50)
	DECLARE @old_LastAccess datetime
	DECLARE @LastAccess datetime
	DECLARE @old_LastUser_ID int
	DECLARE @LastUser_ID int
	DECLARE @old_LastTimeLog datetime
	DECLARE @LastTimeLog datetime
	DECLARE @old_HandleNumber int
	DECLARE @HandleNumber int
	DECLARE @old_Status bit
	DECLARE @Status bit
	DECLARE @old_SDK nvarchar(100)
	DECLARE @SDK nvarchar(100)
	DECLARE @old_DeviceUniqueID nvarchar(16)
	DECLARE @DeviceUniqueID nvarchar(16)
	DECLARE @old_IsUseDHCP bit
	DECLARE @IsUseDHCP bit
	DECLARE @old_SubNetMask nvarchar(100)
	DECLARE @SubNetMask nvarchar(100)
	DECLARE @old_GatewayIP_Address nvarchar(100)
	DECLARE @GatewayIP_Address nvarchar(100)
	DECLARE @old_ServerIP_Address nvarchar(100)
	DECLARE @ServerIP_Address nvarchar(100)
	DECLARE @old_ServerPortNumber int
	DECLARE @ServerPortNumber int
	DECLARE @old_EventOutType int
	DECLARE @EventOutType int
	DECLARE @old_StatusCode int
	DECLARE @StatusCode int
	DECLARE @old_DeviceUsage nvarchar(20)
	DECLARE @DeviceUsage nvarchar(20)
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Machine_Id,
		@old_ConnectionType,
		@ConnectionType,
		@old_IP_Address,
		@IP_Address,
		@old_MAC_Address,
		@MAC_Address,
		@old_TCP_PortNumber,
		@TCP_PortNumber,
		@old_SerialPortNumber,
		@SerialPortNumber,
		@old_BaudRate,
		@BaudRate,
		@old_Location,
		@Location,
		@old_LastAccess,
		@LastAccess,
		@old_LastUser_ID,
		@LastUser_ID,
		@old_LastTimeLog,
		@LastTimeLog,
		@old_HandleNumber,
		@HandleNumber,
		@old_Status,
		@Status,
		@old_SDK,
		@SDK,
		@old_DeviceUniqueID,
		@DeviceUniqueID,
		@old_IsUseDHCP,
		@IsUseDHCP,
		@old_SubNetMask,
		@SubNetMask,
		@old_GatewayIP_Address,
		@GatewayIP_Address,
		@old_ServerIP_Address,
		@ServerIP_Address,
		@old_ServerPortNumber,
		@ServerPortNumber,
		@old_EventOutType,
		@EventOutType,
		@old_StatusCode,
		@StatusCode,
		@old_DeviceUsage,
		@DeviceUsage,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Machine_xpoView_update]
			@Machine_Id,
			@old_ConnectionType,
			@ConnectionType,
			@old_IP_Address,
			@IP_Address,
			@old_MAC_Address,
			@MAC_Address,
			@old_TCP_PortNumber,
			@TCP_PortNumber,
			@old_SerialPortNumber,
			@SerialPortNumber,
			@old_BaudRate,
			@BaudRate,
			@old_Location,
			@Location,
			@old_LastAccess,
			@LastAccess,
			@old_LastUser_ID,
			@LastUser_ID,
			@old_LastTimeLog,
			@LastTimeLog,
			@old_HandleNumber,
			@HandleNumber,
			@old_Status,
			@Status,
			@old_SDK,
			@SDK,
			@old_DeviceUniqueID,
			@DeviceUniqueID,
			@old_IsUseDHCP,
			@IsUseDHCP,
			@old_SubNetMask,
			@SubNetMask,
			@old_GatewayIP_Address,
			@GatewayIP_Address,
			@old_ServerIP_Address,
			@ServerIP_Address,
			@old_ServerPortNumber,
			@ServerPortNumber,
			@old_EventOutType,
			@EventOutType,
			@old_StatusCode,
			@StatusCode,
			@old_DeviceUsage,
			@DeviceUsage,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Machine_Id,
			@old_ConnectionType,
			@ConnectionType,
			@old_IP_Address,
			@IP_Address,
			@old_MAC_Address,
			@MAC_Address,
			@old_TCP_PortNumber,
			@TCP_PortNumber,
			@old_SerialPortNumber,
			@SerialPortNumber,
			@old_BaudRate,
			@BaudRate,
			@old_Location,
			@Location,
			@old_LastAccess,
			@LastAccess,
			@old_LastUser_ID,
			@LastUser_ID,
			@old_LastTimeLog,
			@LastTimeLog,
			@old_HandleNumber,
			@HandleNumber,
			@old_Status,
			@Status,
			@old_SDK,
			@SDK,
			@old_DeviceUniqueID,
			@DeviceUniqueID,
			@old_IsUseDHCP,
			@IsUseDHCP,
			@old_SubNetMask,
			@SubNetMask,
			@old_GatewayIP_Address,
			@GatewayIP_Address,
			@old_ServerIP_Address,
			@ServerIP_Address,
			@old_ServerPortNumber,
			@ServerPortNumber,
			@old_EventOutType,
			@EventOutType,
			@old_StatusCode,
			@StatusCode,
			@old_DeviceUsage,
			@DeviceUsage,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_Machine_xpoView_delete]
ON [Machine_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[Machine_Id],
			[ConnectionType],
			[IP_Address],
			[MAC_Address],
			[TCP_PortNumber],
			[SerialPortNumber],
			[BaudRate],
			[Location],
			[LastAccess],
			[LastUser_ID],
			[LastTimeLog],
			[HandleNumber],
			[Status],
			[SDK],
			[DeviceUniqueID],
			[IsUseDHCP],
			[SubNetMask],
			[GatewayIP_Address],
			[ServerIP_Address],
			[ServerPortNumber],
			[EventOutType],
			[StatusCode],
			[DeviceUsage],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @Machine_Id int
	DECLARE @ConnectionType nvarchar(10)
	DECLARE @IP_Address nvarchar(15)
	DECLARE @MAC_Address nvarchar(17)
	DECLARE @TCP_PortNumber int
	DECLARE @SerialPortNumber int
	DECLARE @BaudRate int
	DECLARE @Location nvarchar(50)
	DECLARE @LastAccess datetime
	DECLARE @LastUser_ID int
	DECLARE @LastTimeLog datetime
	DECLARE @HandleNumber int
	DECLARE @Status bit
	DECLARE @SDK nvarchar(100)
	DECLARE @DeviceUniqueID nvarchar(16)
	DECLARE @IsUseDHCP bit
	DECLARE @SubNetMask nvarchar(100)
	DECLARE @GatewayIP_Address nvarchar(100)
	DECLARE @ServerIP_Address nvarchar(100)
	DECLARE @ServerPortNumber int
	DECLARE @EventOutType int
	DECLARE @StatusCode int
	DECLARE @DeviceUsage nvarchar(20)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Machine_Id,
		@ConnectionType,
		@IP_Address,
		@MAC_Address,
		@TCP_PortNumber,
		@SerialPortNumber,
		@BaudRate,
		@Location,
		@LastAccess,
		@LastUser_ID,
		@LastTimeLog,
		@HandleNumber,
		@Status,
		@SDK,
		@DeviceUniqueID,
		@IsUseDHCP,
		@SubNetMask,
		@GatewayIP_Address,
		@ServerIP_Address,
		@ServerPortNumber,
		@EventOutType,
		@StatusCode,
		@DeviceUsage,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Machine_xpoView_delete]
			@Machine_Id,
			@ConnectionType,
			@IP_Address,
			@MAC_Address,
			@TCP_PortNumber,
			@SerialPortNumber,
			@BaudRate,
			@Location,
			@LastAccess,
			@LastUser_ID,
			@LastTimeLog,
			@HandleNumber,
			@Status,
			@SDK,
			@DeviceUniqueID,
			@IsUseDHCP,
			@SubNetMask,
			@GatewayIP_Address,
			@ServerIP_Address,
			@ServerPortNumber,
			@EventOutType,
			@StatusCode,
			@DeviceUsage,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Machine_Id,
			@ConnectionType,
			@IP_Address,
			@MAC_Address,
			@TCP_PortNumber,
			@SerialPortNumber,
			@BaudRate,
			@Location,
			@LastAccess,
			@LastUser_ID,
			@LastTimeLog,
			@HandleNumber,
			@Status,
			@SDK,
			@DeviceUniqueID,
			@IsUseDHCP,
			@SubNetMask,
			@GatewayIP_Address,
			@ServerIP_Address,
			@ServerPortNumber,
			@EventOutType,
			@StatusCode,
			@DeviceUsage,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [Event_xpoView] AS
	SELECT
		[EventCode],
		[SDK],
		[Description],
		[OptimisticLockField],
		[GCRecord]
	FROM [Event]
GO
CREATE PROCEDURE [sp_Event_xpoView_insert]
	@EventCode int,
	@SDK nvarchar(100),
	@Description nvarchar(75),
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [Event](
			[EventCode],
			[SDK],
			[Description],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@EventCode,
			@SDK,
			@Description,
			@OptimisticLockField,
			@GCRecord
		);
	END TRY
	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(4000);
		DECLARE @ErrorSeverity INT;
		DECLARE @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(),
			@ErrorSeverity = ERROR_SEVERITY(),
			@ErrorState = ERROR_STATE();
		RAISERROR(
			@ErrorMessage,
			@ErrorSeverity,
			@ErrorState
		);
	END CATCH
END
GO
CREATE PROCEDURE [sp_Event_xpoView_update]
	@EventCode int,
	@SDK nvarchar(100),
	@old_Description nvarchar(75),
	@Description nvarchar(75),
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [Event] SET
		[Description]=@Description,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[EventCode] = @EventCode AND
		[SDK] = @SDK
GO
CREATE PROCEDURE [sp_Event_xpoView_delete]
	@EventCode int,
	@SDK nvarchar(100),
	@old_Description nvarchar(75),
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [Event] WHERE
		[EventCode] = @EventCode AND
		[SDK] = @SDK
GO
CREATE TRIGGER [t_Event_xpoView_insert]
ON [Event_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[EventCode],
			[SDK],
			[Description],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @EventCode int
	DECLARE @SDK nvarchar(100)
	DECLARE @Description nvarchar(75)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@EventCode,
		@SDK,
		@Description,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Event_xpoView_insert]
			@EventCode,
			@SDK,
			@Description,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@EventCode,
			@SDK,
			@Description,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_Event_xpoView_update]
ON [Event_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[EventCode],
			i.[SDK],
			d.[Description] as [old_Description],
			i.[Description],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[EventCode] = d.[EventCode] AND
				i.[SDK] = d.[SDK]
	OPEN @cur
	DECLARE @EventCode int
	DECLARE @SDK nvarchar(100)
	DECLARE @old_Description nvarchar(75)
	DECLARE @Description nvarchar(75)
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@EventCode,
		@SDK,
		@old_Description,
		@Description,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Event_xpoView_update]
			@EventCode,
			@SDK,
			@old_Description,
			@Description,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@EventCode,
			@SDK,
			@old_Description,
			@Description,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_Event_xpoView_delete]
ON [Event_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[EventCode],
			[SDK],
			[Description],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @EventCode int
	DECLARE @SDK nvarchar(100)
	DECLARE @Description nvarchar(75)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@EventCode,
		@SDK,
		@Description,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Event_xpoView_delete]
			@EventCode,
			@SDK,
			@Description,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@EventCode,
			@SDK,
			@Description,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [LogType_xpoView] AS
	SELECT
		[CheckType],
		[SDK],
		[Description],
		[OptimisticLockField],
		[GCRecord]
	FROM [LogType]
GO
CREATE PROCEDURE [sp_LogType_xpoView_insert]
	@CheckType tinyint,
	@SDK nvarchar(100),
	@Description nvarchar(15),
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [LogType](
			[CheckType],
			[SDK],
			[Description],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@CheckType,
			@SDK,
			@Description,
			@OptimisticLockField,
			@GCRecord
		);
	END TRY
	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(4000);
		DECLARE @ErrorSeverity INT;
		DECLARE @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(),
			@ErrorSeverity = ERROR_SEVERITY(),
			@ErrorState = ERROR_STATE();
		RAISERROR(
			@ErrorMessage,
			@ErrorSeverity,
			@ErrorState
		);
	END CATCH
END
GO
CREATE PROCEDURE [sp_LogType_xpoView_update]
	@CheckType tinyint,
	@SDK nvarchar(100),
	@old_Description nvarchar(15),
	@Description nvarchar(15),
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [LogType] SET
		[Description]=@Description,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[CheckType] = @CheckType AND
		[SDK] = @SDK
GO
CREATE PROCEDURE [sp_LogType_xpoView_delete]
	@CheckType tinyint,
	@SDK nvarchar(100),
	@old_Description nvarchar(15),
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [LogType] WHERE
		[CheckType] = @CheckType AND
		[SDK] = @SDK
GO
CREATE TRIGGER [t_LogType_xpoView_insert]
ON [LogType_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[CheckType],
			[SDK],
			[Description],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @CheckType tinyint
	DECLARE @SDK nvarchar(100)
	DECLARE @Description nvarchar(15)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@CheckType,
		@SDK,
		@Description,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_LogType_xpoView_insert]
			@CheckType,
			@SDK,
			@Description,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@CheckType,
			@SDK,
			@Description,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_LogType_xpoView_update]
ON [LogType_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[CheckType],
			i.[SDK],
			d.[Description] as [old_Description],
			i.[Description],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[CheckType] = d.[CheckType] AND
				i.[SDK] = d.[SDK]
	OPEN @cur
	DECLARE @CheckType tinyint
	DECLARE @SDK nvarchar(100)
	DECLARE @old_Description nvarchar(15)
	DECLARE @Description nvarchar(15)
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@CheckType,
		@SDK,
		@old_Description,
		@Description,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_LogType_xpoView_update]
			@CheckType,
			@SDK,
			@old_Description,
			@Description,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@CheckType,
			@SDK,
			@old_Description,
			@Description,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_LogType_xpoView_delete]
ON [LogType_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[CheckType],
			[SDK],
			[Description],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @CheckType tinyint
	DECLARE @SDK nvarchar(100)
	DECLARE @Description nvarchar(15)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@CheckType,
		@SDK,
		@Description,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_LogType_xpoView_delete]
			@CheckType,
			@SDK,
			@Description,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@CheckType,
			@SDK,
			@Description,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [Template_xpoView] AS
	SELECT
		[Template_ID],
		[User_ID],
		[Finger_ID],
		[Template],
		[OptimisticLockField],
		[GCRecord]
	FROM [Template]
GO
CREATE PROCEDURE [sp_Template_xpoView_insert]
	@Template_ID int,
	@User_ID int,
	@Finger_ID int,
	@Template varbinary(max),
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [Template](
			[Template_ID],
			[User_ID],
			[Finger_ID],
			[Template],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@Template_ID,
			@User_ID,
			@Finger_ID,
			@Template,
			@OptimisticLockField,
			@GCRecord
		);
	END TRY
	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(4000);
		DECLARE @ErrorSeverity INT;
		DECLARE @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(),
			@ErrorSeverity = ERROR_SEVERITY(),
			@ErrorState = ERROR_STATE();
		RAISERROR(
			@ErrorMessage,
			@ErrorSeverity,
			@ErrorState
		);
	END CATCH
END
GO
CREATE PROCEDURE [sp_Template_xpoView_update]
	@Template_ID int,
	@old_User_ID int,
	@User_ID int,
	@old_Finger_ID int,
	@Finger_ID int,
	@old_Template varbinary(max),
	@Template varbinary(max),
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [Template] SET
		[User_ID]=@User_ID,
		[Finger_ID]=@Finger_ID,
		[Template]=@Template,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[Template_ID] = @Template_ID
GO
CREATE PROCEDURE [sp_Template_xpoView_delete]
	@Template_ID int,
	@old_User_ID int,
	@old_Finger_ID int,
	@old_Template varbinary(max),
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [Template] WHERE
		[Template_ID] = @Template_ID
GO
CREATE TRIGGER [t_Template_xpoView_insert]
ON [Template_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[Template_ID],
			[User_ID],
			[Finger_ID],
			[Template],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @Template_ID int
	DECLARE @User_ID int
	DECLARE @Finger_ID int
	DECLARE @Template varbinary(max)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Template_ID,
		@User_ID,
		@Finger_ID,
		@Template,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Template_xpoView_insert]
			@Template_ID,
			@User_ID,
			@Finger_ID,
			@Template,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Template_ID,
			@User_ID,
			@Finger_ID,
			@Template,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_Template_xpoView_update]
ON [Template_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[Template_ID],
			d.[User_ID] as [old_User_ID],
			i.[User_ID],
			d.[Finger_ID] as [old_Finger_ID],
			i.[Finger_ID],
			d.[Template] as [old_Template],
			i.[Template],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[Template_ID] = d.[Template_ID]
	OPEN @cur
	DECLARE @Template_ID int
	DECLARE @old_User_ID int
	DECLARE @User_ID int
	DECLARE @old_Finger_ID int
	DECLARE @Finger_ID int
	DECLARE @old_Template varbinary(max)
	DECLARE @Template varbinary(max)
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Template_ID,
		@old_User_ID,
		@User_ID,
		@old_Finger_ID,
		@Finger_ID,
		@old_Template,
		@Template,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Template_xpoView_update]
			@Template_ID,
			@old_User_ID,
			@User_ID,
			@old_Finger_ID,
			@Finger_ID,
			@old_Template,
			@Template,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Template_ID,
			@old_User_ID,
			@User_ID,
			@old_Finger_ID,
			@Finger_ID,
			@old_Template,
			@Template,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_Template_xpoView_delete]
ON [Template_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[Template_ID],
			[User_ID],
			[Finger_ID],
			[Template],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @Template_ID int
	DECLARE @User_ID int
	DECLARE @Finger_ID int
	DECLARE @Template varbinary(max)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Template_ID,
		@User_ID,
		@Finger_ID,
		@Template,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Template_xpoView_delete]
			@Template_ID,
			@User_ID,
			@Finger_ID,
			@Template,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Template_ID,
			@User_ID,
			@Finger_ID,
			@Template,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [Template1_xpoView] AS
	SELECT
		[TEMPLATEID],
		[USERID],
		[FINGERID],
		[TEMPLATE],
		[TEMPLATE2],
		[BITMAPPICTURE],
		[BITMAPPICTURE2],
		[BITMAPPICTURE3],
		[BITMAPPICTURE4],
		[USETYPE],
		[TEMPLATE3],
		[EMACHINENUM],
		[TEMPLATE1],
		[OptimisticLockField],
		[GCRecord]
	FROM [Template1]
GO
CREATE PROCEDURE [sp_Template1_xpoView_insert]
	@TEMPLATEID int,
	@USERID int,
	@FINGERID int,
	@TEMPLATE varbinary(max),
	@TEMPLATE2 varbinary(max),
	@BITMAPPICTURE varbinary(max),
	@BITMAPPICTURE2 varbinary(max),
	@BITMAPPICTURE3 varbinary(max),
	@BITMAPPICTURE4 varbinary(max),
	@USETYPE smallint,
	@TEMPLATE3 varbinary(max),
	@EMACHINENUM nvarchar(3),
	@TEMPLATE1 varbinary(max),
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [Template1](
			[TEMPLATEID],
			[USERID],
			[FINGERID],
			[TEMPLATE],
			[TEMPLATE2],
			[BITMAPPICTURE],
			[BITMAPPICTURE2],
			[BITMAPPICTURE3],
			[BITMAPPICTURE4],
			[USETYPE],
			[TEMPLATE3],
			[EMACHINENUM],
			[TEMPLATE1],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@TEMPLATEID,
			@USERID,
			@FINGERID,
			@TEMPLATE,
			@TEMPLATE2,
			@BITMAPPICTURE,
			@BITMAPPICTURE2,
			@BITMAPPICTURE3,
			@BITMAPPICTURE4,
			@USETYPE,
			@TEMPLATE3,
			@EMACHINENUM,
			@TEMPLATE1,
			@OptimisticLockField,
			@GCRecord
		);
	END TRY
	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(4000);
		DECLARE @ErrorSeverity INT;
		DECLARE @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(),
			@ErrorSeverity = ERROR_SEVERITY(),
			@ErrorState = ERROR_STATE();
		RAISERROR(
			@ErrorMessage,
			@ErrorSeverity,
			@ErrorState
		);
	END CATCH
END
GO
CREATE PROCEDURE [sp_Template1_xpoView_update]
	@TEMPLATEID int,
	@old_USERID int,
	@USERID int,
	@old_FINGERID int,
	@FINGERID int,
	@old_TEMPLATE varbinary(max),
	@TEMPLATE varbinary(max),
	@old_TEMPLATE2 varbinary(max),
	@TEMPLATE2 varbinary(max),
	@old_BITMAPPICTURE varbinary(max),
	@BITMAPPICTURE varbinary(max),
	@old_BITMAPPICTURE2 varbinary(max),
	@BITMAPPICTURE2 varbinary(max),
	@old_BITMAPPICTURE3 varbinary(max),
	@BITMAPPICTURE3 varbinary(max),
	@old_BITMAPPICTURE4 varbinary(max),
	@BITMAPPICTURE4 varbinary(max),
	@old_USETYPE smallint,
	@USETYPE smallint,
	@old_TEMPLATE3 varbinary(max),
	@TEMPLATE3 varbinary(max),
	@old_EMACHINENUM nvarchar(3),
	@EMACHINENUM nvarchar(3),
	@old_TEMPLATE1 varbinary(max),
	@TEMPLATE1 varbinary(max),
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [Template1] SET
		[USERID]=@USERID,
		[FINGERID]=@FINGERID,
		[TEMPLATE]=@TEMPLATE,
		[TEMPLATE2]=@TEMPLATE2,
		[BITMAPPICTURE]=@BITMAPPICTURE,
		[BITMAPPICTURE2]=@BITMAPPICTURE2,
		[BITMAPPICTURE3]=@BITMAPPICTURE3,
		[BITMAPPICTURE4]=@BITMAPPICTURE4,
		[USETYPE]=@USETYPE,
		[TEMPLATE3]=@TEMPLATE3,
		[EMACHINENUM]=@EMACHINENUM,
		[TEMPLATE1]=@TEMPLATE1,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[TEMPLATEID] = @TEMPLATEID
GO
CREATE PROCEDURE [sp_Template1_xpoView_delete]
	@TEMPLATEID int,
	@old_USERID int,
	@old_FINGERID int,
	@old_TEMPLATE varbinary(max),
	@old_TEMPLATE2 varbinary(max),
	@old_BITMAPPICTURE varbinary(max),
	@old_BITMAPPICTURE2 varbinary(max),
	@old_BITMAPPICTURE3 varbinary(max),
	@old_BITMAPPICTURE4 varbinary(max),
	@old_USETYPE smallint,
	@old_TEMPLATE3 varbinary(max),
	@old_EMACHINENUM nvarchar(3),
	@old_TEMPLATE1 varbinary(max),
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [Template1] WHERE
		[TEMPLATEID] = @TEMPLATEID
GO
CREATE TRIGGER [t_Template1_xpoView_insert]
ON [Template1_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[TEMPLATEID],
			[USERID],
			[FINGERID],
			[TEMPLATE],
			[TEMPLATE2],
			[BITMAPPICTURE],
			[BITMAPPICTURE2],
			[BITMAPPICTURE3],
			[BITMAPPICTURE4],
			[USETYPE],
			[TEMPLATE3],
			[EMACHINENUM],
			[TEMPLATE1],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @TEMPLATEID int
	DECLARE @USERID int
	DECLARE @FINGERID int
	DECLARE @TEMPLATE varbinary(max)
	DECLARE @TEMPLATE2 varbinary(max)
	DECLARE @BITMAPPICTURE varbinary(max)
	DECLARE @BITMAPPICTURE2 varbinary(max)
	DECLARE @BITMAPPICTURE3 varbinary(max)
	DECLARE @BITMAPPICTURE4 varbinary(max)
	DECLARE @USETYPE smallint
	DECLARE @TEMPLATE3 varbinary(max)
	DECLARE @EMACHINENUM nvarchar(3)
	DECLARE @TEMPLATE1 varbinary(max)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@TEMPLATEID,
		@USERID,
		@FINGERID,
		@TEMPLATE,
		@TEMPLATE2,
		@BITMAPPICTURE,
		@BITMAPPICTURE2,
		@BITMAPPICTURE3,
		@BITMAPPICTURE4,
		@USETYPE,
		@TEMPLATE3,
		@EMACHINENUM,
		@TEMPLATE1,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Template1_xpoView_insert]
			@TEMPLATEID,
			@USERID,
			@FINGERID,
			@TEMPLATE,
			@TEMPLATE2,
			@BITMAPPICTURE,
			@BITMAPPICTURE2,
			@BITMAPPICTURE3,
			@BITMAPPICTURE4,
			@USETYPE,
			@TEMPLATE3,
			@EMACHINENUM,
			@TEMPLATE1,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@TEMPLATEID,
			@USERID,
			@FINGERID,
			@TEMPLATE,
			@TEMPLATE2,
			@BITMAPPICTURE,
			@BITMAPPICTURE2,
			@BITMAPPICTURE3,
			@BITMAPPICTURE4,
			@USETYPE,
			@TEMPLATE3,
			@EMACHINENUM,
			@TEMPLATE1,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_Template1_xpoView_update]
ON [Template1_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[TEMPLATEID],
			d.[USERID] as [old_USERID],
			i.[USERID],
			d.[FINGERID] as [old_FINGERID],
			i.[FINGERID],
			d.[TEMPLATE] as [old_TEMPLATE],
			i.[TEMPLATE],
			d.[TEMPLATE2] as [old_TEMPLATE2],
			i.[TEMPLATE2],
			d.[BITMAPPICTURE] as [old_BITMAPPICTURE],
			i.[BITMAPPICTURE],
			d.[BITMAPPICTURE2] as [old_BITMAPPICTURE2],
			i.[BITMAPPICTURE2],
			d.[BITMAPPICTURE3] as [old_BITMAPPICTURE3],
			i.[BITMAPPICTURE3],
			d.[BITMAPPICTURE4] as [old_BITMAPPICTURE4],
			i.[BITMAPPICTURE4],
			d.[USETYPE] as [old_USETYPE],
			i.[USETYPE],
			d.[TEMPLATE3] as [old_TEMPLATE3],
			i.[TEMPLATE3],
			d.[EMACHINENUM] as [old_EMACHINENUM],
			i.[EMACHINENUM],
			d.[TEMPLATE1] as [old_TEMPLATE1],
			i.[TEMPLATE1],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[TEMPLATEID] = d.[TEMPLATEID]
	OPEN @cur
	DECLARE @TEMPLATEID int
	DECLARE @old_USERID int
	DECLARE @USERID int
	DECLARE @old_FINGERID int
	DECLARE @FINGERID int
	DECLARE @old_TEMPLATE varbinary(max)
	DECLARE @TEMPLATE varbinary(max)
	DECLARE @old_TEMPLATE2 varbinary(max)
	DECLARE @TEMPLATE2 varbinary(max)
	DECLARE @old_BITMAPPICTURE varbinary(max)
	DECLARE @BITMAPPICTURE varbinary(max)
	DECLARE @old_BITMAPPICTURE2 varbinary(max)
	DECLARE @BITMAPPICTURE2 varbinary(max)
	DECLARE @old_BITMAPPICTURE3 varbinary(max)
	DECLARE @BITMAPPICTURE3 varbinary(max)
	DECLARE @old_BITMAPPICTURE4 varbinary(max)
	DECLARE @BITMAPPICTURE4 varbinary(max)
	DECLARE @old_USETYPE smallint
	DECLARE @USETYPE smallint
	DECLARE @old_TEMPLATE3 varbinary(max)
	DECLARE @TEMPLATE3 varbinary(max)
	DECLARE @old_EMACHINENUM nvarchar(3)
	DECLARE @EMACHINENUM nvarchar(3)
	DECLARE @old_TEMPLATE1 varbinary(max)
	DECLARE @TEMPLATE1 varbinary(max)
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@TEMPLATEID,
		@old_USERID,
		@USERID,
		@old_FINGERID,
		@FINGERID,
		@old_TEMPLATE,
		@TEMPLATE,
		@old_TEMPLATE2,
		@TEMPLATE2,
		@old_BITMAPPICTURE,
		@BITMAPPICTURE,
		@old_BITMAPPICTURE2,
		@BITMAPPICTURE2,
		@old_BITMAPPICTURE3,
		@BITMAPPICTURE3,
		@old_BITMAPPICTURE4,
		@BITMAPPICTURE4,
		@old_USETYPE,
		@USETYPE,
		@old_TEMPLATE3,
		@TEMPLATE3,
		@old_EMACHINENUM,
		@EMACHINENUM,
		@old_TEMPLATE1,
		@TEMPLATE1,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Template1_xpoView_update]
			@TEMPLATEID,
			@old_USERID,
			@USERID,
			@old_FINGERID,
			@FINGERID,
			@old_TEMPLATE,
			@TEMPLATE,
			@old_TEMPLATE2,
			@TEMPLATE2,
			@old_BITMAPPICTURE,
			@BITMAPPICTURE,
			@old_BITMAPPICTURE2,
			@BITMAPPICTURE2,
			@old_BITMAPPICTURE3,
			@BITMAPPICTURE3,
			@old_BITMAPPICTURE4,
			@BITMAPPICTURE4,
			@old_USETYPE,
			@USETYPE,
			@old_TEMPLATE3,
			@TEMPLATE3,
			@old_EMACHINENUM,
			@EMACHINENUM,
			@old_TEMPLATE1,
			@TEMPLATE1,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@TEMPLATEID,
			@old_USERID,
			@USERID,
			@old_FINGERID,
			@FINGERID,
			@old_TEMPLATE,
			@TEMPLATE,
			@old_TEMPLATE2,
			@TEMPLATE2,
			@old_BITMAPPICTURE,
			@BITMAPPICTURE,
			@old_BITMAPPICTURE2,
			@BITMAPPICTURE2,
			@old_BITMAPPICTURE3,
			@BITMAPPICTURE3,
			@old_BITMAPPICTURE4,
			@BITMAPPICTURE4,
			@old_USETYPE,
			@USETYPE,
			@old_TEMPLATE3,
			@TEMPLATE3,
			@old_EMACHINENUM,
			@EMACHINENUM,
			@old_TEMPLATE1,
			@TEMPLATE1,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_Template1_xpoView_delete]
ON [Template1_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[TEMPLATEID],
			[USERID],
			[FINGERID],
			[TEMPLATE],
			[TEMPLATE2],
			[BITMAPPICTURE],
			[BITMAPPICTURE2],
			[BITMAPPICTURE3],
			[BITMAPPICTURE4],
			[USETYPE],
			[TEMPLATE3],
			[EMACHINENUM],
			[TEMPLATE1],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @TEMPLATEID int
	DECLARE @USERID int
	DECLARE @FINGERID int
	DECLARE @TEMPLATE varbinary(max)
	DECLARE @TEMPLATE2 varbinary(max)
	DECLARE @BITMAPPICTURE varbinary(max)
	DECLARE @BITMAPPICTURE2 varbinary(max)
	DECLARE @BITMAPPICTURE3 varbinary(max)
	DECLARE @BITMAPPICTURE4 varbinary(max)
	DECLARE @USETYPE smallint
	DECLARE @TEMPLATE3 varbinary(max)
	DECLARE @EMACHINENUM nvarchar(3)
	DECLARE @TEMPLATE1 varbinary(max)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@TEMPLATEID,
		@USERID,
		@FINGERID,
		@TEMPLATE,
		@TEMPLATE2,
		@BITMAPPICTURE,
		@BITMAPPICTURE2,
		@BITMAPPICTURE3,
		@BITMAPPICTURE4,
		@USETYPE,
		@TEMPLATE3,
		@EMACHINENUM,
		@TEMPLATE1,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Template1_xpoView_delete]
			@TEMPLATEID,
			@USERID,
			@FINGERID,
			@TEMPLATE,
			@TEMPLATE2,
			@BITMAPPICTURE,
			@BITMAPPICTURE2,
			@BITMAPPICTURE3,
			@BITMAPPICTURE4,
			@USETYPE,
			@TEMPLATE3,
			@EMACHINENUM,
			@TEMPLATE1,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@TEMPLATEID,
			@USERID,
			@FINGERID,
			@TEMPLATE,
			@TEMPLATE2,
			@BITMAPPICTURE,
			@BITMAPPICTURE2,
			@BITMAPPICTURE3,
			@BITMAPPICTURE4,
			@USETYPE,
			@TEMPLATE3,
			@EMACHINENUM,
			@TEMPLATE1,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [User_xpoView] AS
	SELECT
		[User_Id],
		[Employee_Id],
		[LastName],
		[FirstName],
		[MiddleName],
		[NameSuffix],
		[Gender],
		[Religion],
		[DateAdded],
		[PersonnelId],
		[DeviceDeptId],
		[Privilege],
		[JobPositionCode],
		[Photo],
		[JobStatus],
		[IsLoggingDisabled],
		[Nickname],
		[IsActive],
		[DateHired],
		[DateOut],
		[OptimisticLockField],
		[GCRecord]
	FROM [User]
GO
CREATE PROCEDURE [sp_User_xpoView_insert]
	@User_Id int,
	@Employee_Id int,
	@LastName nvarchar(50),
	@FirstName nvarchar(50),
	@MiddleName nvarchar(50),
	@NameSuffix nvarchar(10),
	@Gender nchar(1),
	@Religion nvarchar(25),
	@DateAdded datetime,
	@PersonnelId int,
	@DeviceDeptId int,
	@Privilege tinyint,
	@JobPositionCode int,
	@Photo varbinary(max),
	@JobStatus nvarchar(100),
	@IsLoggingDisabled bit,
	@Nickname nvarchar(100),
	@IsActive bit,
	@DateHired datetime,
	@DateOut datetime,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [User](
			[User_Id],
			[Employee_Id],
			[LastName],
			[FirstName],
			[MiddleName],
			[NameSuffix],
			[Gender],
			[Religion],
			[DateAdded],
			[PersonnelId],
			[DeviceDeptId],
			[Privilege],
			[JobPositionCode],
			[Photo],
			[JobStatus],
			[IsLoggingDisabled],
			[Nickname],
			[IsActive],
			[DateHired],
			[DateOut],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@User_Id,
			@Employee_Id,
			@LastName,
			@FirstName,
			@MiddleName,
			@NameSuffix,
			@Gender,
			@Religion,
			@DateAdded,
			@PersonnelId,
			@DeviceDeptId,
			@Privilege,
			@JobPositionCode,
			@Photo,
			@JobStatus,
			@IsLoggingDisabled,
			@Nickname,
			@IsActive,
			@DateHired,
			@DateOut,
			@OptimisticLockField,
			@GCRecord
		);
	END TRY
	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(4000);
		DECLARE @ErrorSeverity INT;
		DECLARE @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(),
			@ErrorSeverity = ERROR_SEVERITY(),
			@ErrorState = ERROR_STATE();
		RAISERROR(
			@ErrorMessage,
			@ErrorSeverity,
			@ErrorState
		);
	END CATCH
END
GO
CREATE PROCEDURE [sp_User_xpoView_update]
	@User_Id int,
	@old_Employee_Id int,
	@Employee_Id int,
	@old_LastName nvarchar(50),
	@LastName nvarchar(50),
	@old_FirstName nvarchar(50),
	@FirstName nvarchar(50),
	@old_MiddleName nvarchar(50),
	@MiddleName nvarchar(50),
	@old_NameSuffix nvarchar(10),
	@NameSuffix nvarchar(10),
	@old_Gender nchar(1),
	@Gender nchar(1),
	@old_Religion nvarchar(25),
	@Religion nvarchar(25),
	@old_DateAdded datetime,
	@DateAdded datetime,
	@old_PersonnelId int,
	@PersonnelId int,
	@old_DeviceDeptId int,
	@DeviceDeptId int,
	@old_Privilege tinyint,
	@Privilege tinyint,
	@old_JobPositionCode int,
	@JobPositionCode int,
	@old_Photo varbinary(max),
	@Photo varbinary(max),
	@old_JobStatus nvarchar(100),
	@JobStatus nvarchar(100),
	@old_IsLoggingDisabled bit,
	@IsLoggingDisabled bit,
	@old_Nickname nvarchar(100),
	@Nickname nvarchar(100),
	@old_IsActive bit,
	@IsActive bit,
	@old_DateHired datetime,
	@DateHired datetime,
	@old_DateOut datetime,
	@DateOut datetime,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [User] SET
		[Employee_Id]=@Employee_Id,
		[LastName]=@LastName,
		[FirstName]=@FirstName,
		[MiddleName]=@MiddleName,
		[NameSuffix]=@NameSuffix,
		[Gender]=@Gender,
		[Religion]=@Religion,
		[DateAdded]=@DateAdded,
		[PersonnelId]=@PersonnelId,
		[DeviceDeptId]=@DeviceDeptId,
		[Privilege]=@Privilege,
		[JobPositionCode]=@JobPositionCode,
		[Photo]=@Photo,
		[JobStatus]=@JobStatus,
		[IsLoggingDisabled]=@IsLoggingDisabled,
		[Nickname]=@Nickname,
		[IsActive]=@IsActive,
		[DateHired]=@DateHired,
		[DateOut]=@DateOut,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[User_Id] = @User_Id
GO
CREATE PROCEDURE [sp_User_xpoView_delete]
	@User_Id int,
	@old_Employee_Id int,
	@old_LastName nvarchar(50),
	@old_FirstName nvarchar(50),
	@old_MiddleName nvarchar(50),
	@old_NameSuffix nvarchar(10),
	@old_Gender nchar(1),
	@old_Religion nvarchar(25),
	@old_DateAdded datetime,
	@old_PersonnelId int,
	@old_DeviceDeptId int,
	@old_Privilege tinyint,
	@old_JobPositionCode int,
	@old_Photo varbinary(max),
	@old_JobStatus nvarchar(100),
	@old_IsLoggingDisabled bit,
	@old_Nickname nvarchar(100),
	@old_IsActive bit,
	@old_DateHired datetime,
	@old_DateOut datetime,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [User] WHERE
		[User_Id] = @User_Id
GO
CREATE TRIGGER [t_User_xpoView_insert]
ON [User_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[User_Id],
			[Employee_Id],
			[LastName],
			[FirstName],
			[MiddleName],
			[NameSuffix],
			[Gender],
			[Religion],
			[DateAdded],
			[PersonnelId],
			[DeviceDeptId],
			[Privilege],
			[JobPositionCode],
			[Photo],
			[JobStatus],
			[IsLoggingDisabled],
			[Nickname],
			[IsActive],
			[DateHired],
			[DateOut],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @User_Id int
	DECLARE @Employee_Id int
	DECLARE @LastName nvarchar(50)
	DECLARE @FirstName nvarchar(50)
	DECLARE @MiddleName nvarchar(50)
	DECLARE @NameSuffix nvarchar(10)
	DECLARE @Gender nchar(1)
	DECLARE @Religion nvarchar(25)
	DECLARE @DateAdded datetime
	DECLARE @PersonnelId int
	DECLARE @DeviceDeptId int
	DECLARE @Privilege tinyint
	DECLARE @JobPositionCode int
	DECLARE @Photo varbinary(max)
	DECLARE @JobStatus nvarchar(100)
	DECLARE @IsLoggingDisabled bit
	DECLARE @Nickname nvarchar(100)
	DECLARE @IsActive bit
	DECLARE @DateHired datetime
	DECLARE @DateOut datetime
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@User_Id,
		@Employee_Id,
		@LastName,
		@FirstName,
		@MiddleName,
		@NameSuffix,
		@Gender,
		@Religion,
		@DateAdded,
		@PersonnelId,
		@DeviceDeptId,
		@Privilege,
		@JobPositionCode,
		@Photo,
		@JobStatus,
		@IsLoggingDisabled,
		@Nickname,
		@IsActive,
		@DateHired,
		@DateOut,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_User_xpoView_insert]
			@User_Id,
			@Employee_Id,
			@LastName,
			@FirstName,
			@MiddleName,
			@NameSuffix,
			@Gender,
			@Religion,
			@DateAdded,
			@PersonnelId,
			@DeviceDeptId,
			@Privilege,
			@JobPositionCode,
			@Photo,
			@JobStatus,
			@IsLoggingDisabled,
			@Nickname,
			@IsActive,
			@DateHired,
			@DateOut,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@User_Id,
			@Employee_Id,
			@LastName,
			@FirstName,
			@MiddleName,
			@NameSuffix,
			@Gender,
			@Religion,
			@DateAdded,
			@PersonnelId,
			@DeviceDeptId,
			@Privilege,
			@JobPositionCode,
			@Photo,
			@JobStatus,
			@IsLoggingDisabled,
			@Nickname,
			@IsActive,
			@DateHired,
			@DateOut,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_User_xpoView_update]
ON [User_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[User_Id],
			d.[Employee_Id] as [old_Employee_Id],
			i.[Employee_Id],
			d.[LastName] as [old_LastName],
			i.[LastName],
			d.[FirstName] as [old_FirstName],
			i.[FirstName],
			d.[MiddleName] as [old_MiddleName],
			i.[MiddleName],
			d.[NameSuffix] as [old_NameSuffix],
			i.[NameSuffix],
			d.[Gender] as [old_Gender],
			i.[Gender],
			d.[Religion] as [old_Religion],
			i.[Religion],
			d.[DateAdded] as [old_DateAdded],
			i.[DateAdded],
			d.[PersonnelId] as [old_PersonnelId],
			i.[PersonnelId],
			d.[DeviceDeptId] as [old_DeviceDeptId],
			i.[DeviceDeptId],
			d.[Privilege] as [old_Privilege],
			i.[Privilege],
			d.[JobPositionCode] as [old_JobPositionCode],
			i.[JobPositionCode],
			d.[Photo] as [old_Photo],
			i.[Photo],
			d.[JobStatus] as [old_JobStatus],
			i.[JobStatus],
			d.[IsLoggingDisabled] as [old_IsLoggingDisabled],
			i.[IsLoggingDisabled],
			d.[Nickname] as [old_Nickname],
			i.[Nickname],
			d.[IsActive] as [old_IsActive],
			i.[IsActive],
			d.[DateHired] as [old_DateHired],
			i.[DateHired],
			d.[DateOut] as [old_DateOut],
			i.[DateOut],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[User_Id] = d.[User_Id]
	OPEN @cur
	DECLARE @User_Id int
	DECLARE @old_Employee_Id int
	DECLARE @Employee_Id int
	DECLARE @old_LastName nvarchar(50)
	DECLARE @LastName nvarchar(50)
	DECLARE @old_FirstName nvarchar(50)
	DECLARE @FirstName nvarchar(50)
	DECLARE @old_MiddleName nvarchar(50)
	DECLARE @MiddleName nvarchar(50)
	DECLARE @old_NameSuffix nvarchar(10)
	DECLARE @NameSuffix nvarchar(10)
	DECLARE @old_Gender nchar(1)
	DECLARE @Gender nchar(1)
	DECLARE @old_Religion nvarchar(25)
	DECLARE @Religion nvarchar(25)
	DECLARE @old_DateAdded datetime
	DECLARE @DateAdded datetime
	DECLARE @old_PersonnelId int
	DECLARE @PersonnelId int
	DECLARE @old_DeviceDeptId int
	DECLARE @DeviceDeptId int
	DECLARE @old_Privilege tinyint
	DECLARE @Privilege tinyint
	DECLARE @old_JobPositionCode int
	DECLARE @JobPositionCode int
	DECLARE @old_Photo varbinary(max)
	DECLARE @Photo varbinary(max)
	DECLARE @old_JobStatus nvarchar(100)
	DECLARE @JobStatus nvarchar(100)
	DECLARE @old_IsLoggingDisabled bit
	DECLARE @IsLoggingDisabled bit
	DECLARE @old_Nickname nvarchar(100)
	DECLARE @Nickname nvarchar(100)
	DECLARE @old_IsActive bit
	DECLARE @IsActive bit
	DECLARE @old_DateHired datetime
	DECLARE @DateHired datetime
	DECLARE @old_DateOut datetime
	DECLARE @DateOut datetime
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@User_Id,
		@old_Employee_Id,
		@Employee_Id,
		@old_LastName,
		@LastName,
		@old_FirstName,
		@FirstName,
		@old_MiddleName,
		@MiddleName,
		@old_NameSuffix,
		@NameSuffix,
		@old_Gender,
		@Gender,
		@old_Religion,
		@Religion,
		@old_DateAdded,
		@DateAdded,
		@old_PersonnelId,
		@PersonnelId,
		@old_DeviceDeptId,
		@DeviceDeptId,
		@old_Privilege,
		@Privilege,
		@old_JobPositionCode,
		@JobPositionCode,
		@old_Photo,
		@Photo,
		@old_JobStatus,
		@JobStatus,
		@old_IsLoggingDisabled,
		@IsLoggingDisabled,
		@old_Nickname,
		@Nickname,
		@old_IsActive,
		@IsActive,
		@old_DateHired,
		@DateHired,
		@old_DateOut,
		@DateOut,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_User_xpoView_update]
			@User_Id,
			@old_Employee_Id,
			@Employee_Id,
			@old_LastName,
			@LastName,
			@old_FirstName,
			@FirstName,
			@old_MiddleName,
			@MiddleName,
			@old_NameSuffix,
			@NameSuffix,
			@old_Gender,
			@Gender,
			@old_Religion,
			@Religion,
			@old_DateAdded,
			@DateAdded,
			@old_PersonnelId,
			@PersonnelId,
			@old_DeviceDeptId,
			@DeviceDeptId,
			@old_Privilege,
			@Privilege,
			@old_JobPositionCode,
			@JobPositionCode,
			@old_Photo,
			@Photo,
			@old_JobStatus,
			@JobStatus,
			@old_IsLoggingDisabled,
			@IsLoggingDisabled,
			@old_Nickname,
			@Nickname,
			@old_IsActive,
			@IsActive,
			@old_DateHired,
			@DateHired,
			@old_DateOut,
			@DateOut,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@User_Id,
			@old_Employee_Id,
			@Employee_Id,
			@old_LastName,
			@LastName,
			@old_FirstName,
			@FirstName,
			@old_MiddleName,
			@MiddleName,
			@old_NameSuffix,
			@NameSuffix,
			@old_Gender,
			@Gender,
			@old_Religion,
			@Religion,
			@old_DateAdded,
			@DateAdded,
			@old_PersonnelId,
			@PersonnelId,
			@old_DeviceDeptId,
			@DeviceDeptId,
			@old_Privilege,
			@Privilege,
			@old_JobPositionCode,
			@JobPositionCode,
			@old_Photo,
			@Photo,
			@old_JobStatus,
			@JobStatus,
			@old_IsLoggingDisabled,
			@IsLoggingDisabled,
			@old_Nickname,
			@Nickname,
			@old_IsActive,
			@IsActive,
			@old_DateHired,
			@DateHired,
			@old_DateOut,
			@DateOut,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_User_xpoView_delete]
ON [User_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[User_Id],
			[Employee_Id],
			[LastName],
			[FirstName],
			[MiddleName],
			[NameSuffix],
			[Gender],
			[Religion],
			[DateAdded],
			[PersonnelId],
			[DeviceDeptId],
			[Privilege],
			[JobPositionCode],
			[Photo],
			[JobStatus],
			[IsLoggingDisabled],
			[Nickname],
			[IsActive],
			[DateHired],
			[DateOut],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @User_Id int
	DECLARE @Employee_Id int
	DECLARE @LastName nvarchar(50)
	DECLARE @FirstName nvarchar(50)
	DECLARE @MiddleName nvarchar(50)
	DECLARE @NameSuffix nvarchar(10)
	DECLARE @Gender nchar(1)
	DECLARE @Religion nvarchar(25)
	DECLARE @DateAdded datetime
	DECLARE @PersonnelId int
	DECLARE @DeviceDeptId int
	DECLARE @Privilege tinyint
	DECLARE @JobPositionCode int
	DECLARE @Photo varbinary(max)
	DECLARE @JobStatus nvarchar(100)
	DECLARE @IsLoggingDisabled bit
	DECLARE @Nickname nvarchar(100)
	DECLARE @IsActive bit
	DECLARE @DateHired datetime
	DECLARE @DateOut datetime
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@User_Id,
		@Employee_Id,
		@LastName,
		@FirstName,
		@MiddleName,
		@NameSuffix,
		@Gender,
		@Religion,
		@DateAdded,
		@PersonnelId,
		@DeviceDeptId,
		@Privilege,
		@JobPositionCode,
		@Photo,
		@JobStatus,
		@IsLoggingDisabled,
		@Nickname,
		@IsActive,
		@DateHired,
		@DateOut,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_User_xpoView_delete]
			@User_Id,
			@Employee_Id,
			@LastName,
			@FirstName,
			@MiddleName,
			@NameSuffix,
			@Gender,
			@Religion,
			@DateAdded,
			@PersonnelId,
			@DeviceDeptId,
			@Privilege,
			@JobPositionCode,
			@Photo,
			@JobStatus,
			@IsLoggingDisabled,
			@Nickname,
			@IsActive,
			@DateHired,
			@DateOut,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@User_Id,
			@Employee_Id,
			@LastName,
			@FirstName,
			@MiddleName,
			@NameSuffix,
			@Gender,
			@Religion,
			@DateAdded,
			@PersonnelId,
			@DeviceDeptId,
			@Privilege,
			@JobPositionCode,
			@Photo,
			@JobStatus,
			@IsLoggingDisabled,
			@Nickname,
			@IsActive,
			@DateHired,
			@DateOut,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [FilteredTimeLog_xpoView] AS
	SELECT
		[empno],
		[date],
		[time],
		[trantype],
		[pin_no],
		[serial_no],
		[finger],
		[day],
		[node],
		[sec],
		[iomark],
		[remarks],
		[ExportStatus],
		[OptimisticLockField],
		[GCRecord]
	FROM [FilteredTimeLog]
GO
CREATE PROCEDURE [sp_FilteredTimeLog_xpoView_insert]
	@empno nvarchar(8),
	@date datetime,
	@time nvarchar(4),
	@trantype nvarchar(2),
	@pin_no nvarchar(8),
	@serial_no money,
	@finger money,
	@day nvarchar(3),
	@node money,
	@sec nvarchar(2),
	@iomark nvarchar(1),
	@remarks nvarchar(3),
	@ExportStatus bit,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [FilteredTimeLog](
			[empno],
			[date],
			[time],
			[trantype],
			[pin_no],
			[serial_no],
			[finger],
			[day],
			[node],
			[sec],
			[iomark],
			[remarks],
			[ExportStatus],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@empno,
			@date,
			@time,
			@trantype,
			@pin_no,
			@serial_no,
			@finger,
			@day,
			@node,
			@sec,
			@iomark,
			@remarks,
			@ExportStatus,
			@OptimisticLockField,
			@GCRecord
		);
	END TRY
	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(4000);
		DECLARE @ErrorSeverity INT;
		DECLARE @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(),
			@ErrorSeverity = ERROR_SEVERITY(),
			@ErrorState = ERROR_STATE();
		RAISERROR(
			@ErrorMessage,
			@ErrorSeverity,
			@ErrorState
		);
	END CATCH
END
GO
CREATE PROCEDURE [sp_FilteredTimeLog_xpoView_update]
	@empno nvarchar(8),
	@date datetime,
	@time nvarchar(4),
	@trantype nvarchar(2),
	@old_pin_no nvarchar(8),
	@pin_no nvarchar(8),
	@old_serial_no money,
	@serial_no money,
	@old_finger money,
	@finger money,
	@old_day nvarchar(3),
	@day nvarchar(3),
	@old_node money,
	@node money,
	@old_sec nvarchar(2),
	@sec nvarchar(2),
	@old_iomark nvarchar(1),
	@iomark nvarchar(1),
	@old_remarks nvarchar(3),
	@remarks nvarchar(3),
	@old_ExportStatus bit,
	@ExportStatus bit,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [FilteredTimeLog] SET
		[pin_no]=@pin_no,
		[serial_no]=@serial_no,
		[finger]=@finger,
		[day]=@day,
		[node]=@node,
		[sec]=@sec,
		[iomark]=@iomark,
		[remarks]=@remarks,
		[ExportStatus]=@ExportStatus,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[empno] = @empno AND
		[date] = @date AND
		[time] = @time AND
		[trantype] = @trantype
GO
CREATE PROCEDURE [sp_FilteredTimeLog_xpoView_delete]
	@empno nvarchar(8),
	@date datetime,
	@time nvarchar(4),
	@trantype nvarchar(2),
	@old_pin_no nvarchar(8),
	@old_serial_no money,
	@old_finger money,
	@old_day nvarchar(3),
	@old_node money,
	@old_sec nvarchar(2),
	@old_iomark nvarchar(1),
	@old_remarks nvarchar(3),
	@old_ExportStatus bit,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [FilteredTimeLog] WHERE
		[empno] = @empno AND
		[date] = @date AND
		[time] = @time AND
		[trantype] = @trantype
GO
CREATE TRIGGER [t_FilteredTimeLog_xpoView_insert]
ON [FilteredTimeLog_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[empno],
			[date],
			[time],
			[trantype],
			[pin_no],
			[serial_no],
			[finger],
			[day],
			[node],
			[sec],
			[iomark],
			[remarks],
			[ExportStatus],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @empno nvarchar(8)
	DECLARE @date datetime
	DECLARE @time nvarchar(4)
	DECLARE @trantype nvarchar(2)
	DECLARE @pin_no nvarchar(8)
	DECLARE @serial_no money
	DECLARE @finger money
	DECLARE @day nvarchar(3)
	DECLARE @node money
	DECLARE @sec nvarchar(2)
	DECLARE @iomark nvarchar(1)
	DECLARE @remarks nvarchar(3)
	DECLARE @ExportStatus bit
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@empno,
		@date,
		@time,
		@trantype,
		@pin_no,
		@serial_no,
		@finger,
		@day,
		@node,
		@sec,
		@iomark,
		@remarks,
		@ExportStatus,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_FilteredTimeLog_xpoView_insert]
			@empno,
			@date,
			@time,
			@trantype,
			@pin_no,
			@serial_no,
			@finger,
			@day,
			@node,
			@sec,
			@iomark,
			@remarks,
			@ExportStatus,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@empno,
			@date,
			@time,
			@trantype,
			@pin_no,
			@serial_no,
			@finger,
			@day,
			@node,
			@sec,
			@iomark,
			@remarks,
			@ExportStatus,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_FilteredTimeLog_xpoView_update]
ON [FilteredTimeLog_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[empno],
			i.[date],
			i.[time],
			i.[trantype],
			d.[pin_no] as [old_pin_no],
			i.[pin_no],
			d.[serial_no] as [old_serial_no],
			i.[serial_no],
			d.[finger] as [old_finger],
			i.[finger],
			d.[day] as [old_day],
			i.[day],
			d.[node] as [old_node],
			i.[node],
			d.[sec] as [old_sec],
			i.[sec],
			d.[iomark] as [old_iomark],
			i.[iomark],
			d.[remarks] as [old_remarks],
			i.[remarks],
			d.[ExportStatus] as [old_ExportStatus],
			i.[ExportStatus],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[empno] = d.[empno] AND
				i.[date] = d.[date] AND
				i.[time] = d.[time] AND
				i.[trantype] = d.[trantype]
	OPEN @cur
	DECLARE @empno nvarchar(8)
	DECLARE @date datetime
	DECLARE @time nvarchar(4)
	DECLARE @trantype nvarchar(2)
	DECLARE @old_pin_no nvarchar(8)
	DECLARE @pin_no nvarchar(8)
	DECLARE @old_serial_no money
	DECLARE @serial_no money
	DECLARE @old_finger money
	DECLARE @finger money
	DECLARE @old_day nvarchar(3)
	DECLARE @day nvarchar(3)
	DECLARE @old_node money
	DECLARE @node money
	DECLARE @old_sec nvarchar(2)
	DECLARE @sec nvarchar(2)
	DECLARE @old_iomark nvarchar(1)
	DECLARE @iomark nvarchar(1)
	DECLARE @old_remarks nvarchar(3)
	DECLARE @remarks nvarchar(3)
	DECLARE @old_ExportStatus bit
	DECLARE @ExportStatus bit
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@empno,
		@date,
		@time,
		@trantype,
		@old_pin_no,
		@pin_no,
		@old_serial_no,
		@serial_no,
		@old_finger,
		@finger,
		@old_day,
		@day,
		@old_node,
		@node,
		@old_sec,
		@sec,
		@old_iomark,
		@iomark,
		@old_remarks,
		@remarks,
		@old_ExportStatus,
		@ExportStatus,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_FilteredTimeLog_xpoView_update]
			@empno,
			@date,
			@time,
			@trantype,
			@old_pin_no,
			@pin_no,
			@old_serial_no,
			@serial_no,
			@old_finger,
			@finger,
			@old_day,
			@day,
			@old_node,
			@node,
			@old_sec,
			@sec,
			@old_iomark,
			@iomark,
			@old_remarks,
			@remarks,
			@old_ExportStatus,
			@ExportStatus,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@empno,
			@date,
			@time,
			@trantype,
			@old_pin_no,
			@pin_no,
			@old_serial_no,
			@serial_no,
			@old_finger,
			@finger,
			@old_day,
			@day,
			@old_node,
			@node,
			@old_sec,
			@sec,
			@old_iomark,
			@iomark,
			@old_remarks,
			@remarks,
			@old_ExportStatus,
			@ExportStatus,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_FilteredTimeLog_xpoView_delete]
ON [FilteredTimeLog_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[empno],
			[date],
			[time],
			[trantype],
			[pin_no],
			[serial_no],
			[finger],
			[day],
			[node],
			[sec],
			[iomark],
			[remarks],
			[ExportStatus],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @empno nvarchar(8)
	DECLARE @date datetime
	DECLARE @time nvarchar(4)
	DECLARE @trantype nvarchar(2)
	DECLARE @pin_no nvarchar(8)
	DECLARE @serial_no money
	DECLARE @finger money
	DECLARE @day nvarchar(3)
	DECLARE @node money
	DECLARE @sec nvarchar(2)
	DECLARE @iomark nvarchar(1)
	DECLARE @remarks nvarchar(3)
	DECLARE @ExportStatus bit
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@empno,
		@date,
		@time,
		@trantype,
		@pin_no,
		@serial_no,
		@finger,
		@day,
		@node,
		@sec,
		@iomark,
		@remarks,
		@ExportStatus,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_FilteredTimeLog_xpoView_delete]
			@empno,
			@date,
			@time,
			@trantype,
			@pin_no,
			@serial_no,
			@finger,
			@day,
			@node,
			@sec,
			@iomark,
			@remarks,
			@ExportStatus,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@empno,
			@date,
			@time,
			@trantype,
			@pin_no,
			@serial_no,
			@finger,
			@day,
			@node,
			@sec,
			@iomark,
			@remarks,
			@ExportStatus,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [UserLog_xpoView] AS
	SELECT
		[User_Id],
		[CheckTime],
		[CheckType],
		[VerifyCode],
		[Machine_ID],
		[VerifyMode],
		[OptimisticLockField],
		[GCRecord]
	FROM [UserLog]
GO
CREATE PROCEDURE [sp_UserLog_xpoView_insert]
	@User_Id int,
	@CheckTime datetime,
	@CheckType tinyint,
	@VerifyCode int,
	@Machine_ID int,
	@VerifyMode int,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [UserLog](
			[User_Id],
			[CheckTime],
			[CheckType],
			[VerifyCode],
			[Machine_ID],
			[VerifyMode],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@User_Id,
			@CheckTime,
			@CheckType,
			@VerifyCode,
			@Machine_ID,
			@VerifyMode,
			@OptimisticLockField,
			@GCRecord
		);
	END TRY
	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(4000);
		DECLARE @ErrorSeverity INT;
		DECLARE @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(),
			@ErrorSeverity = ERROR_SEVERITY(),
			@ErrorState = ERROR_STATE();
		RAISERROR(
			@ErrorMessage,
			@ErrorSeverity,
			@ErrorState
		);
	END CATCH
END
GO
CREATE PROCEDURE [sp_UserLog_xpoView_update]
	@User_Id int,
	@CheckTime datetime,
	@CheckType tinyint,
	@old_VerifyCode int,
	@VerifyCode int,
	@old_Machine_ID int,
	@Machine_ID int,
	@old_VerifyMode int,
	@VerifyMode int,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [UserLog] SET
		[VerifyCode]=@VerifyCode,
		[Machine_ID]=@Machine_ID,
		[VerifyMode]=@VerifyMode,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[User_Id] = @User_Id AND
		[CheckTime] = @CheckTime AND
		[CheckType] = @CheckType
GO
CREATE PROCEDURE [sp_UserLog_xpoView_delete]
	@User_Id int,
	@CheckTime datetime,
	@CheckType tinyint,
	@old_VerifyCode int,
	@old_Machine_ID int,
	@old_VerifyMode int,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [UserLog] WHERE
		[User_Id] = @User_Id AND
		[CheckTime] = @CheckTime AND
		[CheckType] = @CheckType
GO
CREATE TRIGGER [t_UserLog_xpoView_insert]
ON [UserLog_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[User_Id],
			[CheckTime],
			[CheckType],
			[VerifyCode],
			[Machine_ID],
			[VerifyMode],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @User_Id int
	DECLARE @CheckTime datetime
	DECLARE @CheckType tinyint
	DECLARE @VerifyCode int
	DECLARE @Machine_ID int
	DECLARE @VerifyMode int
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@User_Id,
		@CheckTime,
		@CheckType,
		@VerifyCode,
		@Machine_ID,
		@VerifyMode,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_UserLog_xpoView_insert]
			@User_Id,
			@CheckTime,
			@CheckType,
			@VerifyCode,
			@Machine_ID,
			@VerifyMode,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@User_Id,
			@CheckTime,
			@CheckType,
			@VerifyCode,
			@Machine_ID,
			@VerifyMode,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_UserLog_xpoView_update]
ON [UserLog_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[User_Id],
			i.[CheckTime],
			i.[CheckType],
			d.[VerifyCode] as [old_VerifyCode],
			i.[VerifyCode],
			d.[Machine_ID] as [old_Machine_ID],
			i.[Machine_ID],
			d.[VerifyMode] as [old_VerifyMode],
			i.[VerifyMode],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[User_Id] = d.[User_Id] AND
				i.[CheckTime] = d.[CheckTime] AND
				i.[CheckType] = d.[CheckType]
	OPEN @cur
	DECLARE @User_Id int
	DECLARE @CheckTime datetime
	DECLARE @CheckType tinyint
	DECLARE @old_VerifyCode int
	DECLARE @VerifyCode int
	DECLARE @old_Machine_ID int
	DECLARE @Machine_ID int
	DECLARE @old_VerifyMode int
	DECLARE @VerifyMode int
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@User_Id,
		@CheckTime,
		@CheckType,
		@old_VerifyCode,
		@VerifyCode,
		@old_Machine_ID,
		@Machine_ID,
		@old_VerifyMode,
		@VerifyMode,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_UserLog_xpoView_update]
			@User_Id,
			@CheckTime,
			@CheckType,
			@old_VerifyCode,
			@VerifyCode,
			@old_Machine_ID,
			@Machine_ID,
			@old_VerifyMode,
			@VerifyMode,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@User_Id,
			@CheckTime,
			@CheckType,
			@old_VerifyCode,
			@VerifyCode,
			@old_Machine_ID,
			@Machine_ID,
			@old_VerifyMode,
			@VerifyMode,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_UserLog_xpoView_delete]
ON [UserLog_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[User_Id],
			[CheckTime],
			[CheckType],
			[VerifyCode],
			[Machine_ID],
			[VerifyMode],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @User_Id int
	DECLARE @CheckTime datetime
	DECLARE @CheckType tinyint
	DECLARE @VerifyCode int
	DECLARE @Machine_ID int
	DECLARE @VerifyMode int
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@User_Id,
		@CheckTime,
		@CheckType,
		@VerifyCode,
		@Machine_ID,
		@VerifyMode,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_UserLog_xpoView_delete]
			@User_Id,
			@CheckTime,
			@CheckType,
			@VerifyCode,
			@Machine_ID,
			@VerifyMode,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@User_Id,
			@CheckTime,
			@CheckType,
			@VerifyCode,
			@Machine_ID,
			@VerifyMode,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [EnrollData_xpoView] AS
	SELECT
		[EnrollNumber],
		[BackupNumber],
		[EMachineNumber],
		[Privilege],
		[ByteData],
		[Password],
		[SourceDeviceID],
		[TextData],
		[Machine_SDK],
		[OptimisticLockField],
		[GCRecord]
	FROM [EnrollData]
GO
CREATE PROCEDURE [sp_EnrollData_xpoView_insert]
	@EnrollNumber int,
	@BackupNumber int,
	@EMachineNumber int,
	@Privilege int,
	@ByteData varbinary(max),
	@Password int,
	@SourceDeviceID nvarchar(100),
	@TextData nvarchar(100),
	@Machine_SDK nvarchar(5),
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [EnrollData](
			[EnrollNumber],
			[BackupNumber],
			[EMachineNumber],
			[Privilege],
			[ByteData],
			[Password],
			[SourceDeviceID],
			[TextData],
			[Machine_SDK],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@EnrollNumber,
			@BackupNumber,
			@EMachineNumber,
			@Privilege,
			@ByteData,
			@Password,
			@SourceDeviceID,
			@TextData,
			@Machine_SDK,
			@OptimisticLockField,
			@GCRecord
		);
	END TRY
	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(4000);
		DECLARE @ErrorSeverity INT;
		DECLARE @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(),
			@ErrorSeverity = ERROR_SEVERITY(),
			@ErrorState = ERROR_STATE();
		RAISERROR(
			@ErrorMessage,
			@ErrorSeverity,
			@ErrorState
		);
	END CATCH
END
GO
CREATE PROCEDURE [sp_EnrollData_xpoView_update]
	@EnrollNumber int,
	@BackupNumber int,
	@old_EMachineNumber int,
	@EMachineNumber int,
	@old_Privilege int,
	@Privilege int,
	@old_ByteData varbinary(max),
	@ByteData varbinary(max),
	@old_Password int,
	@Password int,
	@old_SourceDeviceID nvarchar(100),
	@SourceDeviceID nvarchar(100),
	@old_TextData nvarchar(100),
	@TextData nvarchar(100),
	@old_Machine_SDK nvarchar(5),
	@Machine_SDK nvarchar(5),
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [EnrollData] SET
		[EMachineNumber]=@EMachineNumber,
		[Privilege]=@Privilege,
		[ByteData]=@ByteData,
		[Password]=@Password,
		[SourceDeviceID]=@SourceDeviceID,
		[TextData]=@TextData,
		[Machine_SDK]=@Machine_SDK,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[EnrollNumber] = @EnrollNumber AND
		[BackupNumber] = @BackupNumber
GO
CREATE PROCEDURE [sp_EnrollData_xpoView_delete]
	@EnrollNumber int,
	@BackupNumber int,
	@old_EMachineNumber int,
	@old_Privilege int,
	@old_ByteData varbinary(max),
	@old_Password int,
	@old_SourceDeviceID nvarchar(100),
	@old_TextData nvarchar(100),
	@old_Machine_SDK nvarchar(5),
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [EnrollData] WHERE
		[EnrollNumber] = @EnrollNumber AND
		[BackupNumber] = @BackupNumber
GO
CREATE TRIGGER [t_EnrollData_xpoView_insert]
ON [EnrollData_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[EnrollNumber],
			[BackupNumber],
			[EMachineNumber],
			[Privilege],
			[ByteData],
			[Password],
			[SourceDeviceID],
			[TextData],
			[Machine_SDK],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @EnrollNumber int
	DECLARE @BackupNumber int
	DECLARE @EMachineNumber int
	DECLARE @Privilege int
	DECLARE @ByteData varbinary(max)
	DECLARE @Password int
	DECLARE @SourceDeviceID nvarchar(100)
	DECLARE @TextData nvarchar(100)
	DECLARE @Machine_SDK nvarchar(5)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@EnrollNumber,
		@BackupNumber,
		@EMachineNumber,
		@Privilege,
		@ByteData,
		@Password,
		@SourceDeviceID,
		@TextData,
		@Machine_SDK,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_EnrollData_xpoView_insert]
			@EnrollNumber,
			@BackupNumber,
			@EMachineNumber,
			@Privilege,
			@ByteData,
			@Password,
			@SourceDeviceID,
			@TextData,
			@Machine_SDK,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@EnrollNumber,
			@BackupNumber,
			@EMachineNumber,
			@Privilege,
			@ByteData,
			@Password,
			@SourceDeviceID,
			@TextData,
			@Machine_SDK,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_EnrollData_xpoView_update]
ON [EnrollData_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[EnrollNumber],
			i.[BackupNumber],
			d.[EMachineNumber] as [old_EMachineNumber],
			i.[EMachineNumber],
			d.[Privilege] as [old_Privilege],
			i.[Privilege],
			d.[ByteData] as [old_ByteData],
			i.[ByteData],
			d.[Password] as [old_Password],
			i.[Password],
			d.[SourceDeviceID] as [old_SourceDeviceID],
			i.[SourceDeviceID],
			d.[TextData] as [old_TextData],
			i.[TextData],
			d.[Machine_SDK] as [old_Machine_SDK],
			i.[Machine_SDK],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[EnrollNumber] = d.[EnrollNumber] AND
				i.[BackupNumber] = d.[BackupNumber]
	OPEN @cur
	DECLARE @EnrollNumber int
	DECLARE @BackupNumber int
	DECLARE @old_EMachineNumber int
	DECLARE @EMachineNumber int
	DECLARE @old_Privilege int
	DECLARE @Privilege int
	DECLARE @old_ByteData varbinary(max)
	DECLARE @ByteData varbinary(max)
	DECLARE @old_Password int
	DECLARE @Password int
	DECLARE @old_SourceDeviceID nvarchar(100)
	DECLARE @SourceDeviceID nvarchar(100)
	DECLARE @old_TextData nvarchar(100)
	DECLARE @TextData nvarchar(100)
	DECLARE @old_Machine_SDK nvarchar(5)
	DECLARE @Machine_SDK nvarchar(5)
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@EnrollNumber,
		@BackupNumber,
		@old_EMachineNumber,
		@EMachineNumber,
		@old_Privilege,
		@Privilege,
		@old_ByteData,
		@ByteData,
		@old_Password,
		@Password,
		@old_SourceDeviceID,
		@SourceDeviceID,
		@old_TextData,
		@TextData,
		@old_Machine_SDK,
		@Machine_SDK,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_EnrollData_xpoView_update]
			@EnrollNumber,
			@BackupNumber,
			@old_EMachineNumber,
			@EMachineNumber,
			@old_Privilege,
			@Privilege,
			@old_ByteData,
			@ByteData,
			@old_Password,
			@Password,
			@old_SourceDeviceID,
			@SourceDeviceID,
			@old_TextData,
			@TextData,
			@old_Machine_SDK,
			@Machine_SDK,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@EnrollNumber,
			@BackupNumber,
			@old_EMachineNumber,
			@EMachineNumber,
			@old_Privilege,
			@Privilege,
			@old_ByteData,
			@ByteData,
			@old_Password,
			@Password,
			@old_SourceDeviceID,
			@SourceDeviceID,
			@old_TextData,
			@TextData,
			@old_Machine_SDK,
			@Machine_SDK,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_EnrollData_xpoView_delete]
ON [EnrollData_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[EnrollNumber],
			[BackupNumber],
			[EMachineNumber],
			[Privilege],
			[ByteData],
			[Password],
			[SourceDeviceID],
			[TextData],
			[Machine_SDK],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @EnrollNumber int
	DECLARE @BackupNumber int
	DECLARE @EMachineNumber int
	DECLARE @Privilege int
	DECLARE @ByteData varbinary(max)
	DECLARE @Password int
	DECLARE @SourceDeviceID nvarchar(100)
	DECLARE @TextData nvarchar(100)
	DECLARE @Machine_SDK nvarchar(5)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@EnrollNumber,
		@BackupNumber,
		@EMachineNumber,
		@Privilege,
		@ByteData,
		@Password,
		@SourceDeviceID,
		@TextData,
		@Machine_SDK,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_EnrollData_xpoView_delete]
			@EnrollNumber,
			@BackupNumber,
			@EMachineNumber,
			@Privilege,
			@ByteData,
			@Password,
			@SourceDeviceID,
			@TextData,
			@Machine_SDK,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@EnrollNumber,
			@BackupNumber,
			@EMachineNumber,
			@Privilege,
			@ByteData,
			@Password,
			@SourceDeviceID,
			@TextData,
			@Machine_SDK,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [Office_xpoView] AS
	SELECT
		[OfficeCode],
		[OfficeName],
		[ShortName],
		[PreparedBy],
		[PreparedByPosition],
		[NotedBy],
		[NotedByPosition],
		[ApprovedBy],
		[ApprovedByPosition],
		[PayrollJournalSheet1Path],
		[PayrollJournalSheet2Path],
		[FunctionCode],
		[PreparedByEmpId],
		[Address],
		[NotedByEmpId],
		[ApprovedByEmpId],
		[IsCMDelegated],
		[IsPayrollIncluded],
		[LGUCode],
		[EMailAddress],
		[DeviceDeptId]
	FROM [Office]
GO
CREATE PROCEDURE [sp_Office_xpoView_insert]
	@OfficeCode nvarchar(3),
	@OfficeName nvarchar(50),
	@ShortName nvarchar(50),
	@PreparedBy nvarchar(50),
	@PreparedByPosition nvarchar(50),
	@NotedBy nvarchar(50),
	@NotedByPosition nvarchar(50),
	@ApprovedBy nvarchar(50),
	@ApprovedByPosition nvarchar(50),
	@PayrollJournalSheet1Path nvarchar(255),
	@PayrollJournalSheet2Path nvarchar(255),
	@FunctionCode nvarchar(6),
	@PreparedByEmpId int,
	@Address nvarchar(50),
	@NotedByEmpId int,
	@ApprovedByEmpId int,
	@IsCMDelegated bit,
	@IsPayrollIncluded bit,
	@LGUCode nvarchar(10),
	@EMailAddress nvarchar(50),
	@DeviceDeptId int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [Office](
			[OfficeCode],
			[OfficeName],
			[ShortName],
			[PreparedBy],
			[PreparedByPosition],
			[NotedBy],
			[NotedByPosition],
			[ApprovedBy],
			[ApprovedByPosition],
			[PayrollJournalSheet1Path],
			[PayrollJournalSheet2Path],
			[FunctionCode],
			[PreparedByEmpId],
			[Address],
			[NotedByEmpId],
			[ApprovedByEmpId],
			[IsCMDelegated],
			[IsPayrollIncluded],
			[LGUCode],
			[EMailAddress],
			[DeviceDeptId]
		)
		VALUES(
			@OfficeCode,
			@OfficeName,
			@ShortName,
			@PreparedBy,
			@PreparedByPosition,
			@NotedBy,
			@NotedByPosition,
			@ApprovedBy,
			@ApprovedByPosition,
			@PayrollJournalSheet1Path,
			@PayrollJournalSheet2Path,
			@FunctionCode,
			@PreparedByEmpId,
			@Address,
			@NotedByEmpId,
			@ApprovedByEmpId,
			@IsCMDelegated,
			@IsPayrollIncluded,
			@LGUCode,
			@EMailAddress,
			@DeviceDeptId
		);
	END TRY
	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(4000);
		DECLARE @ErrorSeverity INT;
		DECLARE @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(),
			@ErrorSeverity = ERROR_SEVERITY(),
			@ErrorState = ERROR_STATE();
		RAISERROR(
			@ErrorMessage,
			@ErrorSeverity,
			@ErrorState
		);
	END CATCH
END
GO
CREATE PROCEDURE [sp_Office_xpoView_update]
	@OfficeCode nvarchar(3),
	@old_OfficeName nvarchar(50),
	@OfficeName nvarchar(50),
	@old_ShortName nvarchar(50),
	@ShortName nvarchar(50),
	@old_PreparedBy nvarchar(50),
	@PreparedBy nvarchar(50),
	@old_PreparedByPosition nvarchar(50),
	@PreparedByPosition nvarchar(50),
	@old_NotedBy nvarchar(50),
	@NotedBy nvarchar(50),
	@old_NotedByPosition nvarchar(50),
	@NotedByPosition nvarchar(50),
	@old_ApprovedBy nvarchar(50),
	@ApprovedBy nvarchar(50),
	@old_ApprovedByPosition nvarchar(50),
	@ApprovedByPosition nvarchar(50),
	@old_PayrollJournalSheet1Path nvarchar(255),
	@PayrollJournalSheet1Path nvarchar(255),
	@old_PayrollJournalSheet2Path nvarchar(255),
	@PayrollJournalSheet2Path nvarchar(255),
	@old_FunctionCode nvarchar(6),
	@FunctionCode nvarchar(6),
	@old_PreparedByEmpId int,
	@PreparedByEmpId int,
	@old_Address nvarchar(50),
	@Address nvarchar(50),
	@old_NotedByEmpId int,
	@NotedByEmpId int,
	@old_ApprovedByEmpId int,
	@ApprovedByEmpId int,
	@old_IsCMDelegated bit,
	@IsCMDelegated bit,
	@old_IsPayrollIncluded bit,
	@IsPayrollIncluded bit,
	@old_LGUCode nvarchar(10),
	@LGUCode nvarchar(10),
	@old_EMailAddress nvarchar(50),
	@EMailAddress nvarchar(50),
	@old_DeviceDeptId int,
	@DeviceDeptId int
AS
	UPDATE [Office] SET
		[OfficeName]=@OfficeName,
		[ShortName]=@ShortName,
		[PreparedBy]=@PreparedBy,
		[PreparedByPosition]=@PreparedByPosition,
		[NotedBy]=@NotedBy,
		[NotedByPosition]=@NotedByPosition,
		[ApprovedBy]=@ApprovedBy,
		[ApprovedByPosition]=@ApprovedByPosition,
		[PayrollJournalSheet1Path]=@PayrollJournalSheet1Path,
		[PayrollJournalSheet2Path]=@PayrollJournalSheet2Path,
		[FunctionCode]=@FunctionCode,
		[PreparedByEmpId]=@PreparedByEmpId,
		[Address]=@Address,
		[NotedByEmpId]=@NotedByEmpId,
		[ApprovedByEmpId]=@ApprovedByEmpId,
		[IsCMDelegated]=@IsCMDelegated,
		[IsPayrollIncluded]=@IsPayrollIncluded,
		[LGUCode]=@LGUCode,
		[EMailAddress]=@EMailAddress,
		[DeviceDeptId]=@DeviceDeptId
	WHERE
		[OfficeCode] = @OfficeCode
GO
CREATE PROCEDURE [sp_Office_xpoView_delete]
	@OfficeCode nvarchar(3),
	@old_OfficeName nvarchar(50),
	@old_ShortName nvarchar(50),
	@old_PreparedBy nvarchar(50),
	@old_PreparedByPosition nvarchar(50),
	@old_NotedBy nvarchar(50),
	@old_NotedByPosition nvarchar(50),
	@old_ApprovedBy nvarchar(50),
	@old_ApprovedByPosition nvarchar(50),
	@old_PayrollJournalSheet1Path nvarchar(255),
	@old_PayrollJournalSheet2Path nvarchar(255),
	@old_FunctionCode nvarchar(6),
	@old_PreparedByEmpId int,
	@old_Address nvarchar(50),
	@old_NotedByEmpId int,
	@old_ApprovedByEmpId int,
	@old_IsCMDelegated bit,
	@old_IsPayrollIncluded bit,
	@old_LGUCode nvarchar(10),
	@old_EMailAddress nvarchar(50),
	@old_DeviceDeptId int
AS
	DELETE FROM [Office] WHERE
		[OfficeCode] = @OfficeCode
GO
CREATE TRIGGER [t_Office_xpoView_insert]
ON [Office_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[OfficeCode],
			[OfficeName],
			[ShortName],
			[PreparedBy],
			[PreparedByPosition],
			[NotedBy],
			[NotedByPosition],
			[ApprovedBy],
			[ApprovedByPosition],
			[PayrollJournalSheet1Path],
			[PayrollJournalSheet2Path],
			[FunctionCode],
			[PreparedByEmpId],
			[Address],
			[NotedByEmpId],
			[ApprovedByEmpId],
			[IsCMDelegated],
			[IsPayrollIncluded],
			[LGUCode],
			[EMailAddress],
			[DeviceDeptId]
		FROM inserted
	OPEN @cur
	DECLARE @OfficeCode nvarchar(3)
	DECLARE @OfficeName nvarchar(50)
	DECLARE @ShortName nvarchar(50)
	DECLARE @PreparedBy nvarchar(50)
	DECLARE @PreparedByPosition nvarchar(50)
	DECLARE @NotedBy nvarchar(50)
	DECLARE @NotedByPosition nvarchar(50)
	DECLARE @ApprovedBy nvarchar(50)
	DECLARE @ApprovedByPosition nvarchar(50)
	DECLARE @PayrollJournalSheet1Path nvarchar(255)
	DECLARE @PayrollJournalSheet2Path nvarchar(255)
	DECLARE @FunctionCode nvarchar(6)
	DECLARE @PreparedByEmpId int
	DECLARE @Address nvarchar(50)
	DECLARE @NotedByEmpId int
	DECLARE @ApprovedByEmpId int
	DECLARE @IsCMDelegated bit
	DECLARE @IsPayrollIncluded bit
	DECLARE @LGUCode nvarchar(10)
	DECLARE @EMailAddress nvarchar(50)
	DECLARE @DeviceDeptId int
	FETCH NEXT FROM @cur INTO
		@OfficeCode,
		@OfficeName,
		@ShortName,
		@PreparedBy,
		@PreparedByPosition,
		@NotedBy,
		@NotedByPosition,
		@ApprovedBy,
		@ApprovedByPosition,
		@PayrollJournalSheet1Path,
		@PayrollJournalSheet2Path,
		@FunctionCode,
		@PreparedByEmpId,
		@Address,
		@NotedByEmpId,
		@ApprovedByEmpId,
		@IsCMDelegated,
		@IsPayrollIncluded,
		@LGUCode,
		@EMailAddress,
		@DeviceDeptId
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Office_xpoView_insert]
			@OfficeCode,
			@OfficeName,
			@ShortName,
			@PreparedBy,
			@PreparedByPosition,
			@NotedBy,
			@NotedByPosition,
			@ApprovedBy,
			@ApprovedByPosition,
			@PayrollJournalSheet1Path,
			@PayrollJournalSheet2Path,
			@FunctionCode,
			@PreparedByEmpId,
			@Address,
			@NotedByEmpId,
			@ApprovedByEmpId,
			@IsCMDelegated,
			@IsPayrollIncluded,
			@LGUCode,
			@EMailAddress,
			@DeviceDeptId
		FETCH NEXT FROM @cur INTO
			@OfficeCode,
			@OfficeName,
			@ShortName,
			@PreparedBy,
			@PreparedByPosition,
			@NotedBy,
			@NotedByPosition,
			@ApprovedBy,
			@ApprovedByPosition,
			@PayrollJournalSheet1Path,
			@PayrollJournalSheet2Path,
			@FunctionCode,
			@PreparedByEmpId,
			@Address,
			@NotedByEmpId,
			@ApprovedByEmpId,
			@IsCMDelegated,
			@IsPayrollIncluded,
			@LGUCode,
			@EMailAddress,
			@DeviceDeptId
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_Office_xpoView_update]
ON [Office_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[OfficeCode],
			d.[OfficeName] as [old_OfficeName],
			i.[OfficeName],
			d.[ShortName] as [old_ShortName],
			i.[ShortName],
			d.[PreparedBy] as [old_PreparedBy],
			i.[PreparedBy],
			d.[PreparedByPosition] as [old_PreparedByPosition],
			i.[PreparedByPosition],
			d.[NotedBy] as [old_NotedBy],
			i.[NotedBy],
			d.[NotedByPosition] as [old_NotedByPosition],
			i.[NotedByPosition],
			d.[ApprovedBy] as [old_ApprovedBy],
			i.[ApprovedBy],
			d.[ApprovedByPosition] as [old_ApprovedByPosition],
			i.[ApprovedByPosition],
			d.[PayrollJournalSheet1Path] as [old_PayrollJournalSheet1Path],
			i.[PayrollJournalSheet1Path],
			d.[PayrollJournalSheet2Path] as [old_PayrollJournalSheet2Path],
			i.[PayrollJournalSheet2Path],
			d.[FunctionCode] as [old_FunctionCode],
			i.[FunctionCode],
			d.[PreparedByEmpId] as [old_PreparedByEmpId],
			i.[PreparedByEmpId],
			d.[Address] as [old_Address],
			i.[Address],
			d.[NotedByEmpId] as [old_NotedByEmpId],
			i.[NotedByEmpId],
			d.[ApprovedByEmpId] as [old_ApprovedByEmpId],
			i.[ApprovedByEmpId],
			d.[IsCMDelegated] as [old_IsCMDelegated],
			i.[IsCMDelegated],
			d.[IsPayrollIncluded] as [old_IsPayrollIncluded],
			i.[IsPayrollIncluded],
			d.[LGUCode] as [old_LGUCode],
			i.[LGUCode],
			d.[EMailAddress] as [old_EMailAddress],
			i.[EMailAddress],
			d.[DeviceDeptId] as [old_DeviceDeptId],
			i.[DeviceDeptId]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[OfficeCode] = d.[OfficeCode]
	OPEN @cur
	DECLARE @OfficeCode nvarchar(3)
	DECLARE @old_OfficeName nvarchar(50)
	DECLARE @OfficeName nvarchar(50)
	DECLARE @old_ShortName nvarchar(50)
	DECLARE @ShortName nvarchar(50)
	DECLARE @old_PreparedBy nvarchar(50)
	DECLARE @PreparedBy nvarchar(50)
	DECLARE @old_PreparedByPosition nvarchar(50)
	DECLARE @PreparedByPosition nvarchar(50)
	DECLARE @old_NotedBy nvarchar(50)
	DECLARE @NotedBy nvarchar(50)
	DECLARE @old_NotedByPosition nvarchar(50)
	DECLARE @NotedByPosition nvarchar(50)
	DECLARE @old_ApprovedBy nvarchar(50)
	DECLARE @ApprovedBy nvarchar(50)
	DECLARE @old_ApprovedByPosition nvarchar(50)
	DECLARE @ApprovedByPosition nvarchar(50)
	DECLARE @old_PayrollJournalSheet1Path nvarchar(255)
	DECLARE @PayrollJournalSheet1Path nvarchar(255)
	DECLARE @old_PayrollJournalSheet2Path nvarchar(255)
	DECLARE @PayrollJournalSheet2Path nvarchar(255)
	DECLARE @old_FunctionCode nvarchar(6)
	DECLARE @FunctionCode nvarchar(6)
	DECLARE @old_PreparedByEmpId int
	DECLARE @PreparedByEmpId int
	DECLARE @old_Address nvarchar(50)
	DECLARE @Address nvarchar(50)
	DECLARE @old_NotedByEmpId int
	DECLARE @NotedByEmpId int
	DECLARE @old_ApprovedByEmpId int
	DECLARE @ApprovedByEmpId int
	DECLARE @old_IsCMDelegated bit
	DECLARE @IsCMDelegated bit
	DECLARE @old_IsPayrollIncluded bit
	DECLARE @IsPayrollIncluded bit
	DECLARE @old_LGUCode nvarchar(10)
	DECLARE @LGUCode nvarchar(10)
	DECLARE @old_EMailAddress nvarchar(50)
	DECLARE @EMailAddress nvarchar(50)
	DECLARE @old_DeviceDeptId int
	DECLARE @DeviceDeptId int
	FETCH NEXT FROM @cur INTO
		@OfficeCode,
		@old_OfficeName,
		@OfficeName,
		@old_ShortName,
		@ShortName,
		@old_PreparedBy,
		@PreparedBy,
		@old_PreparedByPosition,
		@PreparedByPosition,
		@old_NotedBy,
		@NotedBy,
		@old_NotedByPosition,
		@NotedByPosition,
		@old_ApprovedBy,
		@ApprovedBy,
		@old_ApprovedByPosition,
		@ApprovedByPosition,
		@old_PayrollJournalSheet1Path,
		@PayrollJournalSheet1Path,
		@old_PayrollJournalSheet2Path,
		@PayrollJournalSheet2Path,
		@old_FunctionCode,
		@FunctionCode,
		@old_PreparedByEmpId,
		@PreparedByEmpId,
		@old_Address,
		@Address,
		@old_NotedByEmpId,
		@NotedByEmpId,
		@old_ApprovedByEmpId,
		@ApprovedByEmpId,
		@old_IsCMDelegated,
		@IsCMDelegated,
		@old_IsPayrollIncluded,
		@IsPayrollIncluded,
		@old_LGUCode,
		@LGUCode,
		@old_EMailAddress,
		@EMailAddress,
		@old_DeviceDeptId,
		@DeviceDeptId
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Office_xpoView_update]
			@OfficeCode,
			@old_OfficeName,
			@OfficeName,
			@old_ShortName,
			@ShortName,
			@old_PreparedBy,
			@PreparedBy,
			@old_PreparedByPosition,
			@PreparedByPosition,
			@old_NotedBy,
			@NotedBy,
			@old_NotedByPosition,
			@NotedByPosition,
			@old_ApprovedBy,
			@ApprovedBy,
			@old_ApprovedByPosition,
			@ApprovedByPosition,
			@old_PayrollJournalSheet1Path,
			@PayrollJournalSheet1Path,
			@old_PayrollJournalSheet2Path,
			@PayrollJournalSheet2Path,
			@old_FunctionCode,
			@FunctionCode,
			@old_PreparedByEmpId,
			@PreparedByEmpId,
			@old_Address,
			@Address,
			@old_NotedByEmpId,
			@NotedByEmpId,
			@old_ApprovedByEmpId,
			@ApprovedByEmpId,
			@old_IsCMDelegated,
			@IsCMDelegated,
			@old_IsPayrollIncluded,
			@IsPayrollIncluded,
			@old_LGUCode,
			@LGUCode,
			@old_EMailAddress,
			@EMailAddress,
			@old_DeviceDeptId,
			@DeviceDeptId
		FETCH NEXT FROM @cur INTO
			@OfficeCode,
			@old_OfficeName,
			@OfficeName,
			@old_ShortName,
			@ShortName,
			@old_PreparedBy,
			@PreparedBy,
			@old_PreparedByPosition,
			@PreparedByPosition,
			@old_NotedBy,
			@NotedBy,
			@old_NotedByPosition,
			@NotedByPosition,
			@old_ApprovedBy,
			@ApprovedBy,
			@old_ApprovedByPosition,
			@ApprovedByPosition,
			@old_PayrollJournalSheet1Path,
			@PayrollJournalSheet1Path,
			@old_PayrollJournalSheet2Path,
			@PayrollJournalSheet2Path,
			@old_FunctionCode,
			@FunctionCode,
			@old_PreparedByEmpId,
			@PreparedByEmpId,
			@old_Address,
			@Address,
			@old_NotedByEmpId,
			@NotedByEmpId,
			@old_ApprovedByEmpId,
			@ApprovedByEmpId,
			@old_IsCMDelegated,
			@IsCMDelegated,
			@old_IsPayrollIncluded,
			@IsPayrollIncluded,
			@old_LGUCode,
			@LGUCode,
			@old_EMailAddress,
			@EMailAddress,
			@old_DeviceDeptId,
			@DeviceDeptId
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_Office_xpoView_delete]
ON [Office_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[OfficeCode],
			[OfficeName],
			[ShortName],
			[PreparedBy],
			[PreparedByPosition],
			[NotedBy],
			[NotedByPosition],
			[ApprovedBy],
			[ApprovedByPosition],
			[PayrollJournalSheet1Path],
			[PayrollJournalSheet2Path],
			[FunctionCode],
			[PreparedByEmpId],
			[Address],
			[NotedByEmpId],
			[ApprovedByEmpId],
			[IsCMDelegated],
			[IsPayrollIncluded],
			[LGUCode],
			[EMailAddress],
			[DeviceDeptId]
		FROM deleted
	OPEN @cur
	DECLARE @OfficeCode nvarchar(3)
	DECLARE @OfficeName nvarchar(50)
	DECLARE @ShortName nvarchar(50)
	DECLARE @PreparedBy nvarchar(50)
	DECLARE @PreparedByPosition nvarchar(50)
	DECLARE @NotedBy nvarchar(50)
	DECLARE @NotedByPosition nvarchar(50)
	DECLARE @ApprovedBy nvarchar(50)
	DECLARE @ApprovedByPosition nvarchar(50)
	DECLARE @PayrollJournalSheet1Path nvarchar(255)
	DECLARE @PayrollJournalSheet2Path nvarchar(255)
	DECLARE @FunctionCode nvarchar(6)
	DECLARE @PreparedByEmpId int
	DECLARE @Address nvarchar(50)
	DECLARE @NotedByEmpId int
	DECLARE @ApprovedByEmpId int
	DECLARE @IsCMDelegated bit
	DECLARE @IsPayrollIncluded bit
	DECLARE @LGUCode nvarchar(10)
	DECLARE @EMailAddress nvarchar(50)
	DECLARE @DeviceDeptId int
	FETCH NEXT FROM @cur INTO
		@OfficeCode,
		@OfficeName,
		@ShortName,
		@PreparedBy,
		@PreparedByPosition,
		@NotedBy,
		@NotedByPosition,
		@ApprovedBy,
		@ApprovedByPosition,
		@PayrollJournalSheet1Path,
		@PayrollJournalSheet2Path,
		@FunctionCode,
		@PreparedByEmpId,
		@Address,
		@NotedByEmpId,
		@ApprovedByEmpId,
		@IsCMDelegated,
		@IsPayrollIncluded,
		@LGUCode,
		@EMailAddress,
		@DeviceDeptId
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Office_xpoView_delete]
			@OfficeCode,
			@OfficeName,
			@ShortName,
			@PreparedBy,
			@PreparedByPosition,
			@NotedBy,
			@NotedByPosition,
			@ApprovedBy,
			@ApprovedByPosition,
			@PayrollJournalSheet1Path,
			@PayrollJournalSheet2Path,
			@FunctionCode,
			@PreparedByEmpId,
			@Address,
			@NotedByEmpId,
			@ApprovedByEmpId,
			@IsCMDelegated,
			@IsPayrollIncluded,
			@LGUCode,
			@EMailAddress,
			@DeviceDeptId
		FETCH NEXT FROM @cur INTO
			@OfficeCode,
			@OfficeName,
			@ShortName,
			@PreparedBy,
			@PreparedByPosition,
			@NotedBy,
			@NotedByPosition,
			@ApprovedBy,
			@ApprovedByPosition,
			@PayrollJournalSheet1Path,
			@PayrollJournalSheet2Path,
			@FunctionCode,
			@PreparedByEmpId,
			@Address,
			@NotedByEmpId,
			@ApprovedByEmpId,
			@IsCMDelegated,
			@IsPayrollIncluded,
			@LGUCode,
			@EMailAddress,
			@DeviceDeptId
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [VerificationMode_xpoView] AS
	SELECT
		[BackupNumber],
		[VerificationType],
		[OptimisticLockField],
		[GCRecord]
	FROM [VerificationMode]
GO
CREATE PROCEDURE [sp_VerificationMode_xpoView_insert]
	@BackupNumber int,
	@VerificationType nvarchar(100),
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [VerificationMode](
			[BackupNumber],
			[VerificationType],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@BackupNumber,
			@VerificationType,
			@OptimisticLockField,
			@GCRecord
		);
	END TRY
	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(4000);
		DECLARE @ErrorSeverity INT;
		DECLARE @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(),
			@ErrorSeverity = ERROR_SEVERITY(),
			@ErrorState = ERROR_STATE();
		RAISERROR(
			@ErrorMessage,
			@ErrorSeverity,
			@ErrorState
		);
	END CATCH
END
GO
CREATE PROCEDURE [sp_VerificationMode_xpoView_update]
	@BackupNumber int,
	@old_VerificationType nvarchar(100),
	@VerificationType nvarchar(100),
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [VerificationMode] SET
		[VerificationType]=@VerificationType,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[BackupNumber] = @BackupNumber
GO
CREATE PROCEDURE [sp_VerificationMode_xpoView_delete]
	@BackupNumber int,
	@old_VerificationType nvarchar(100),
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [VerificationMode] WHERE
		[BackupNumber] = @BackupNumber
GO
CREATE TRIGGER [t_VerificationMode_xpoView_insert]
ON [VerificationMode_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[BackupNumber],
			[VerificationType],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @BackupNumber int
	DECLARE @VerificationType nvarchar(100)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@BackupNumber,
		@VerificationType,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_VerificationMode_xpoView_insert]
			@BackupNumber,
			@VerificationType,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@BackupNumber,
			@VerificationType,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_VerificationMode_xpoView_update]
ON [VerificationMode_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[BackupNumber],
			d.[VerificationType] as [old_VerificationType],
			i.[VerificationType],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[BackupNumber] = d.[BackupNumber]
	OPEN @cur
	DECLARE @BackupNumber int
	DECLARE @old_VerificationType nvarchar(100)
	DECLARE @VerificationType nvarchar(100)
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@BackupNumber,
		@old_VerificationType,
		@VerificationType,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_VerificationMode_xpoView_update]
			@BackupNumber,
			@old_VerificationType,
			@VerificationType,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@BackupNumber,
			@old_VerificationType,
			@VerificationType,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_VerificationMode_xpoView_delete]
ON [VerificationMode_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[BackupNumber],
			[VerificationType],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @BackupNumber int
	DECLARE @VerificationType nvarchar(100)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@BackupNumber,
		@VerificationType,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_VerificationMode_xpoView_delete]
			@BackupNumber,
			@VerificationType,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@BackupNumber,
			@VerificationType,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [VerificationType_xpoView] AS
	SELECT
		[VerifyTypeId],
		[SDK],
		[Description],
		[OptimisticLockField],
		[GCRecord]
	FROM [VerificationType]
GO
CREATE PROCEDURE [sp_VerificationType_xpoView_insert]
	@VerifyTypeId int,
	@SDK nvarchar(100),
	@Description nvarchar(100),
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [VerificationType](
			[VerifyTypeId],
			[SDK],
			[Description],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@VerifyTypeId,
			@SDK,
			@Description,
			@OptimisticLockField,
			@GCRecord
		);
	END TRY
	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(4000);
		DECLARE @ErrorSeverity INT;
		DECLARE @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(),
			@ErrorSeverity = ERROR_SEVERITY(),
			@ErrorState = ERROR_STATE();
		RAISERROR(
			@ErrorMessage,
			@ErrorSeverity,
			@ErrorState
		);
	END CATCH
END
GO
CREATE PROCEDURE [sp_VerificationType_xpoView_update]
	@VerifyTypeId int,
	@SDK nvarchar(100),
	@old_Description nvarchar(100),
	@Description nvarchar(100),
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [VerificationType] SET
		[Description]=@Description,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[VerifyTypeId] = @VerifyTypeId AND
		[SDK] = @SDK
GO
CREATE PROCEDURE [sp_VerificationType_xpoView_delete]
	@VerifyTypeId int,
	@SDK nvarchar(100),
	@old_Description nvarchar(100),
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [VerificationType] WHERE
		[VerifyTypeId] = @VerifyTypeId AND
		[SDK] = @SDK
GO
CREATE TRIGGER [t_VerificationType_xpoView_insert]
ON [VerificationType_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[VerifyTypeId],
			[SDK],
			[Description],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @VerifyTypeId int
	DECLARE @SDK nvarchar(100)
	DECLARE @Description nvarchar(100)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@VerifyTypeId,
		@SDK,
		@Description,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_VerificationType_xpoView_insert]
			@VerifyTypeId,
			@SDK,
			@Description,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@VerifyTypeId,
			@SDK,
			@Description,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_VerificationType_xpoView_update]
ON [VerificationType_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[VerifyTypeId],
			i.[SDK],
			d.[Description] as [old_Description],
			i.[Description],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[VerifyTypeId] = d.[VerifyTypeId] AND
				i.[SDK] = d.[SDK]
	OPEN @cur
	DECLARE @VerifyTypeId int
	DECLARE @SDK nvarchar(100)
	DECLARE @old_Description nvarchar(100)
	DECLARE @Description nvarchar(100)
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@VerifyTypeId,
		@SDK,
		@old_Description,
		@Description,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_VerificationType_xpoView_update]
			@VerifyTypeId,
			@SDK,
			@old_Description,
			@Description,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@VerifyTypeId,
			@SDK,
			@old_Description,
			@Description,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_VerificationType_xpoView_delete]
ON [VerificationType_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[VerifyTypeId],
			[SDK],
			[Description],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @VerifyTypeId int
	DECLARE @SDK nvarchar(100)
	DECLARE @Description nvarchar(100)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@VerifyTypeId,
		@SDK,
		@Description,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_VerificationType_xpoView_delete]
			@VerifyTypeId,
			@SDK,
			@Description,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@VerifyTypeId,
			@SDK,
			@Description,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [DisabledUser_xpoView] AS
	SELECT
		[User_Id],
		[Machine_ID],
		[TimeStamp],
		[AdminUser],
		[IsDisabled],
		[OptimisticLockField],
		[GCRecord]
	FROM [DisabledUser]
GO
CREATE PROCEDURE [sp_DisabledUser_xpoView_insert]
	@User_Id int,
	@Machine_ID int,
	@TimeStamp datetime,
	@AdminUser nvarchar(100),
	@IsDisabled bit,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [DisabledUser](
			[User_Id],
			[Machine_ID],
			[TimeStamp],
			[AdminUser],
			[IsDisabled],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@User_Id,
			@Machine_ID,
			@TimeStamp,
			@AdminUser,
			@IsDisabled,
			@OptimisticLockField,
			@GCRecord
		);
	END TRY
	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(4000);
		DECLARE @ErrorSeverity INT;
		DECLARE @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(),
			@ErrorSeverity = ERROR_SEVERITY(),
			@ErrorState = ERROR_STATE();
		RAISERROR(
			@ErrorMessage,
			@ErrorSeverity,
			@ErrorState
		);
	END CATCH
END
GO
CREATE PROCEDURE [sp_DisabledUser_xpoView_update]
	@User_Id int,
	@Machine_ID int,
	@old_TimeStamp datetime,
	@TimeStamp datetime,
	@old_AdminUser nvarchar(100),
	@AdminUser nvarchar(100),
	@old_IsDisabled bit,
	@IsDisabled bit,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [DisabledUser] SET
		[TimeStamp]=@TimeStamp,
		[AdminUser]=@AdminUser,
		[IsDisabled]=@IsDisabled,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[User_Id] = @User_Id AND
		[Machine_ID] = @Machine_ID
GO
CREATE PROCEDURE [sp_DisabledUser_xpoView_delete]
	@User_Id int,
	@Machine_ID int,
	@old_TimeStamp datetime,
	@old_AdminUser nvarchar(100),
	@old_IsDisabled bit,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [DisabledUser] WHERE
		[User_Id] = @User_Id AND
		[Machine_ID] = @Machine_ID
GO
CREATE TRIGGER [t_DisabledUser_xpoView_insert]
ON [DisabledUser_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[User_Id],
			[Machine_ID],
			[TimeStamp],
			[AdminUser],
			[IsDisabled],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @User_Id int
	DECLARE @Machine_ID int
	DECLARE @TimeStamp datetime
	DECLARE @AdminUser nvarchar(100)
	DECLARE @IsDisabled bit
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@User_Id,
		@Machine_ID,
		@TimeStamp,
		@AdminUser,
		@IsDisabled,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_DisabledUser_xpoView_insert]
			@User_Id,
			@Machine_ID,
			@TimeStamp,
			@AdminUser,
			@IsDisabled,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@User_Id,
			@Machine_ID,
			@TimeStamp,
			@AdminUser,
			@IsDisabled,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_DisabledUser_xpoView_update]
ON [DisabledUser_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[User_Id],
			i.[Machine_ID],
			d.[TimeStamp] as [old_TimeStamp],
			i.[TimeStamp],
			d.[AdminUser] as [old_AdminUser],
			i.[AdminUser],
			d.[IsDisabled] as [old_IsDisabled],
			i.[IsDisabled],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[User_Id] = d.[User_Id] AND
				i.[Machine_ID] = d.[Machine_ID]
	OPEN @cur
	DECLARE @User_Id int
	DECLARE @Machine_ID int
	DECLARE @old_TimeStamp datetime
	DECLARE @TimeStamp datetime
	DECLARE @old_AdminUser nvarchar(100)
	DECLARE @AdminUser nvarchar(100)
	DECLARE @old_IsDisabled bit
	DECLARE @IsDisabled bit
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@User_Id,
		@Machine_ID,
		@old_TimeStamp,
		@TimeStamp,
		@old_AdminUser,
		@AdminUser,
		@old_IsDisabled,
		@IsDisabled,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_DisabledUser_xpoView_update]
			@User_Id,
			@Machine_ID,
			@old_TimeStamp,
			@TimeStamp,
			@old_AdminUser,
			@AdminUser,
			@old_IsDisabled,
			@IsDisabled,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@User_Id,
			@Machine_ID,
			@old_TimeStamp,
			@TimeStamp,
			@old_AdminUser,
			@AdminUser,
			@old_IsDisabled,
			@IsDisabled,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_DisabledUser_xpoView_delete]
ON [DisabledUser_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[User_Id],
			[Machine_ID],
			[TimeStamp],
			[AdminUser],
			[IsDisabled],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @User_Id int
	DECLARE @Machine_ID int
	DECLARE @TimeStamp datetime
	DECLARE @AdminUser nvarchar(100)
	DECLARE @IsDisabled bit
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@User_Id,
		@Machine_ID,
		@TimeStamp,
		@AdminUser,
		@IsDisabled,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_DisabledUser_xpoView_delete]
			@User_Id,
			@Machine_ID,
			@TimeStamp,
			@AdminUser,
			@IsDisabled,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@User_Id,
			@Machine_ID,
			@TimeStamp,
			@AdminUser,
			@IsDisabled,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [EmployeeView1_xpoView] AS
	SELECT
		[Ecode],
		[LastName],
		[FirstName],
		[MiddleName],
		[Suffix],
		[OfficeCode],
		[Office],
		[PostCode],
		[PositionTitle],
		[Status],
		[Grade],
		[Step],
		[Salary],
		[Term],
		[DateHired],
		[Remarks],
		[DateOut],
		[Photo],
		[OptimisticLockField],
		[GCRecord]
	FROM [EmployeeView1]
GO
CREATE PROCEDURE [sp_EmployeeView1_xpoView_insert]
	@Ecode int,
	@LastName nvarchar(20),
	@FirstName nvarchar(30),
	@MiddleName nvarchar(20),
	@Suffix nvarchar(10),
	@OfficeCode nvarchar(3),
	@Office nvarchar(100),
	@PostCode int,
	@PositionTitle nvarchar(100),
	@Status nvarchar(15),
	@Grade smallint,
	@Step smallint,
	@Salary double precision,
	@Term nvarchar(10),
	@DateHired datetime,
	@Remarks nvarchar(75),
	@DateOut datetime,
	@Photo varbinary(max),
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [EmployeeView1](
			[Ecode],
			[LastName],
			[FirstName],
			[MiddleName],
			[Suffix],
			[OfficeCode],
			[Office],
			[PostCode],
			[PositionTitle],
			[Status],
			[Grade],
			[Step],
			[Salary],
			[Term],
			[DateHired],
			[Remarks],
			[DateOut],
			[Photo],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@Ecode,
			@LastName,
			@FirstName,
			@MiddleName,
			@Suffix,
			@OfficeCode,
			@Office,
			@PostCode,
			@PositionTitle,
			@Status,
			@Grade,
			@Step,
			@Salary,
			@Term,
			@DateHired,
			@Remarks,
			@DateOut,
			@Photo,
			@OptimisticLockField,
			@GCRecord
		);
	END TRY
	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(4000);
		DECLARE @ErrorSeverity INT;
		DECLARE @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(),
			@ErrorSeverity = ERROR_SEVERITY(),
			@ErrorState = ERROR_STATE();
		RAISERROR(
			@ErrorMessage,
			@ErrorSeverity,
			@ErrorState
		);
	END CATCH
END
GO
CREATE PROCEDURE [sp_EmployeeView1_xpoView_update]
	@Ecode int,
	@old_LastName nvarchar(20),
	@LastName nvarchar(20),
	@old_FirstName nvarchar(30),
	@FirstName nvarchar(30),
	@old_MiddleName nvarchar(20),
	@MiddleName nvarchar(20),
	@old_Suffix nvarchar(10),
	@Suffix nvarchar(10),
	@old_OfficeCode nvarchar(3),
	@OfficeCode nvarchar(3),
	@old_Office nvarchar(100),
	@Office nvarchar(100),
	@old_PostCode int,
	@PostCode int,
	@old_PositionTitle nvarchar(100),
	@PositionTitle nvarchar(100),
	@old_Status nvarchar(15),
	@Status nvarchar(15),
	@old_Grade smallint,
	@Grade smallint,
	@old_Step smallint,
	@Step smallint,
	@old_Salary double precision,
	@Salary double precision,
	@old_Term nvarchar(10),
	@Term nvarchar(10),
	@old_DateHired datetime,
	@DateHired datetime,
	@old_Remarks nvarchar(75),
	@Remarks nvarchar(75),
	@old_DateOut datetime,
	@DateOut datetime,
	@old_Photo varbinary(max),
	@Photo varbinary(max),
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [EmployeeView1] SET
		[LastName]=@LastName,
		[FirstName]=@FirstName,
		[MiddleName]=@MiddleName,
		[Suffix]=@Suffix,
		[OfficeCode]=@OfficeCode,
		[Office]=@Office,
		[PostCode]=@PostCode,
		[PositionTitle]=@PositionTitle,
		[Status]=@Status,
		[Grade]=@Grade,
		[Step]=@Step,
		[Salary]=@Salary,
		[Term]=@Term,
		[DateHired]=@DateHired,
		[Remarks]=@Remarks,
		[DateOut]=@DateOut,
		[Photo]=@Photo,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[Ecode] = @Ecode
GO
CREATE PROCEDURE [sp_EmployeeView1_xpoView_delete]
	@Ecode int,
	@old_LastName nvarchar(20),
	@old_FirstName nvarchar(30),
	@old_MiddleName nvarchar(20),
	@old_Suffix nvarchar(10),
	@old_OfficeCode nvarchar(3),
	@old_Office nvarchar(100),
	@old_PostCode int,
	@old_PositionTitle nvarchar(100),
	@old_Status nvarchar(15),
	@old_Grade smallint,
	@old_Step smallint,
	@old_Salary double precision,
	@old_Term nvarchar(10),
	@old_DateHired datetime,
	@old_Remarks nvarchar(75),
	@old_DateOut datetime,
	@old_Photo varbinary(max),
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [EmployeeView1] WHERE
		[Ecode] = @Ecode
GO
CREATE TRIGGER [t_EmployeeView1_xpoView_insert]
ON [EmployeeView1_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[Ecode],
			[LastName],
			[FirstName],
			[MiddleName],
			[Suffix],
			[OfficeCode],
			[Office],
			[PostCode],
			[PositionTitle],
			[Status],
			[Grade],
			[Step],
			[Salary],
			[Term],
			[DateHired],
			[Remarks],
			[DateOut],
			[Photo],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @Ecode int
	DECLARE @LastName nvarchar(20)
	DECLARE @FirstName nvarchar(30)
	DECLARE @MiddleName nvarchar(20)
	DECLARE @Suffix nvarchar(10)
	DECLARE @OfficeCode nvarchar(3)
	DECLARE @Office nvarchar(100)
	DECLARE @PostCode int
	DECLARE @PositionTitle nvarchar(100)
	DECLARE @Status nvarchar(15)
	DECLARE @Grade smallint
	DECLARE @Step smallint
	DECLARE @Salary double precision
	DECLARE @Term nvarchar(10)
	DECLARE @DateHired datetime
	DECLARE @Remarks nvarchar(75)
	DECLARE @DateOut datetime
	DECLARE @Photo varbinary(max)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Ecode,
		@LastName,
		@FirstName,
		@MiddleName,
		@Suffix,
		@OfficeCode,
		@Office,
		@PostCode,
		@PositionTitle,
		@Status,
		@Grade,
		@Step,
		@Salary,
		@Term,
		@DateHired,
		@Remarks,
		@DateOut,
		@Photo,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_EmployeeView1_xpoView_insert]
			@Ecode,
			@LastName,
			@FirstName,
			@MiddleName,
			@Suffix,
			@OfficeCode,
			@Office,
			@PostCode,
			@PositionTitle,
			@Status,
			@Grade,
			@Step,
			@Salary,
			@Term,
			@DateHired,
			@Remarks,
			@DateOut,
			@Photo,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Ecode,
			@LastName,
			@FirstName,
			@MiddleName,
			@Suffix,
			@OfficeCode,
			@Office,
			@PostCode,
			@PositionTitle,
			@Status,
			@Grade,
			@Step,
			@Salary,
			@Term,
			@DateHired,
			@Remarks,
			@DateOut,
			@Photo,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_EmployeeView1_xpoView_update]
ON [EmployeeView1_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[Ecode],
			d.[LastName] as [old_LastName],
			i.[LastName],
			d.[FirstName] as [old_FirstName],
			i.[FirstName],
			d.[MiddleName] as [old_MiddleName],
			i.[MiddleName],
			d.[Suffix] as [old_Suffix],
			i.[Suffix],
			d.[OfficeCode] as [old_OfficeCode],
			i.[OfficeCode],
			d.[Office] as [old_Office],
			i.[Office],
			d.[PostCode] as [old_PostCode],
			i.[PostCode],
			d.[PositionTitle] as [old_PositionTitle],
			i.[PositionTitle],
			d.[Status] as [old_Status],
			i.[Status],
			d.[Grade] as [old_Grade],
			i.[Grade],
			d.[Step] as [old_Step],
			i.[Step],
			d.[Salary] as [old_Salary],
			i.[Salary],
			d.[Term] as [old_Term],
			i.[Term],
			d.[DateHired] as [old_DateHired],
			i.[DateHired],
			d.[Remarks] as [old_Remarks],
			i.[Remarks],
			d.[DateOut] as [old_DateOut],
			i.[DateOut],
			d.[Photo] as [old_Photo],
			i.[Photo],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[Ecode] = d.[Ecode]
	OPEN @cur
	DECLARE @Ecode int
	DECLARE @old_LastName nvarchar(20)
	DECLARE @LastName nvarchar(20)
	DECLARE @old_FirstName nvarchar(30)
	DECLARE @FirstName nvarchar(30)
	DECLARE @old_MiddleName nvarchar(20)
	DECLARE @MiddleName nvarchar(20)
	DECLARE @old_Suffix nvarchar(10)
	DECLARE @Suffix nvarchar(10)
	DECLARE @old_OfficeCode nvarchar(3)
	DECLARE @OfficeCode nvarchar(3)
	DECLARE @old_Office nvarchar(100)
	DECLARE @Office nvarchar(100)
	DECLARE @old_PostCode int
	DECLARE @PostCode int
	DECLARE @old_PositionTitle nvarchar(100)
	DECLARE @PositionTitle nvarchar(100)
	DECLARE @old_Status nvarchar(15)
	DECLARE @Status nvarchar(15)
	DECLARE @old_Grade smallint
	DECLARE @Grade smallint
	DECLARE @old_Step smallint
	DECLARE @Step smallint
	DECLARE @old_Salary double precision
	DECLARE @Salary double precision
	DECLARE @old_Term nvarchar(10)
	DECLARE @Term nvarchar(10)
	DECLARE @old_DateHired datetime
	DECLARE @DateHired datetime
	DECLARE @old_Remarks nvarchar(75)
	DECLARE @Remarks nvarchar(75)
	DECLARE @old_DateOut datetime
	DECLARE @DateOut datetime
	DECLARE @old_Photo varbinary(max)
	DECLARE @Photo varbinary(max)
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Ecode,
		@old_LastName,
		@LastName,
		@old_FirstName,
		@FirstName,
		@old_MiddleName,
		@MiddleName,
		@old_Suffix,
		@Suffix,
		@old_OfficeCode,
		@OfficeCode,
		@old_Office,
		@Office,
		@old_PostCode,
		@PostCode,
		@old_PositionTitle,
		@PositionTitle,
		@old_Status,
		@Status,
		@old_Grade,
		@Grade,
		@old_Step,
		@Step,
		@old_Salary,
		@Salary,
		@old_Term,
		@Term,
		@old_DateHired,
		@DateHired,
		@old_Remarks,
		@Remarks,
		@old_DateOut,
		@DateOut,
		@old_Photo,
		@Photo,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_EmployeeView1_xpoView_update]
			@Ecode,
			@old_LastName,
			@LastName,
			@old_FirstName,
			@FirstName,
			@old_MiddleName,
			@MiddleName,
			@old_Suffix,
			@Suffix,
			@old_OfficeCode,
			@OfficeCode,
			@old_Office,
			@Office,
			@old_PostCode,
			@PostCode,
			@old_PositionTitle,
			@PositionTitle,
			@old_Status,
			@Status,
			@old_Grade,
			@Grade,
			@old_Step,
			@Step,
			@old_Salary,
			@Salary,
			@old_Term,
			@Term,
			@old_DateHired,
			@DateHired,
			@old_Remarks,
			@Remarks,
			@old_DateOut,
			@DateOut,
			@old_Photo,
			@Photo,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Ecode,
			@old_LastName,
			@LastName,
			@old_FirstName,
			@FirstName,
			@old_MiddleName,
			@MiddleName,
			@old_Suffix,
			@Suffix,
			@old_OfficeCode,
			@OfficeCode,
			@old_Office,
			@Office,
			@old_PostCode,
			@PostCode,
			@old_PositionTitle,
			@PositionTitle,
			@old_Status,
			@Status,
			@old_Grade,
			@Grade,
			@old_Step,
			@Step,
			@old_Salary,
			@Salary,
			@old_Term,
			@Term,
			@old_DateHired,
			@DateHired,
			@old_Remarks,
			@Remarks,
			@old_DateOut,
			@DateOut,
			@old_Photo,
			@Photo,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_EmployeeView1_xpoView_delete]
ON [EmployeeView1_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[Ecode],
			[LastName],
			[FirstName],
			[MiddleName],
			[Suffix],
			[OfficeCode],
			[Office],
			[PostCode],
			[PositionTitle],
			[Status],
			[Grade],
			[Step],
			[Salary],
			[Term],
			[DateHired],
			[Remarks],
			[DateOut],
			[Photo],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @Ecode int
	DECLARE @LastName nvarchar(20)
	DECLARE @FirstName nvarchar(30)
	DECLARE @MiddleName nvarchar(20)
	DECLARE @Suffix nvarchar(10)
	DECLARE @OfficeCode nvarchar(3)
	DECLARE @Office nvarchar(100)
	DECLARE @PostCode int
	DECLARE @PositionTitle nvarchar(100)
	DECLARE @Status nvarchar(15)
	DECLARE @Grade smallint
	DECLARE @Step smallint
	DECLARE @Salary double precision
	DECLARE @Term nvarchar(10)
	DECLARE @DateHired datetime
	DECLARE @Remarks nvarchar(75)
	DECLARE @DateOut datetime
	DECLARE @Photo varbinary(max)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Ecode,
		@LastName,
		@FirstName,
		@MiddleName,
		@Suffix,
		@OfficeCode,
		@Office,
		@PostCode,
		@PositionTitle,
		@Status,
		@Grade,
		@Step,
		@Salary,
		@Term,
		@DateHired,
		@Remarks,
		@DateOut,
		@Photo,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_EmployeeView1_xpoView_delete]
			@Ecode,
			@LastName,
			@FirstName,
			@MiddleName,
			@Suffix,
			@OfficeCode,
			@Office,
			@PostCode,
			@PositionTitle,
			@Status,
			@Grade,
			@Step,
			@Salary,
			@Term,
			@DateHired,
			@Remarks,
			@DateOut,
			@Photo,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Ecode,
			@LastName,
			@FirstName,
			@MiddleName,
			@Suffix,
			@OfficeCode,
			@Office,
			@PostCode,
			@PositionTitle,
			@Status,
			@Grade,
			@Step,
			@Salary,
			@Term,
			@DateHired,
			@Remarks,
			@DateOut,
			@Photo,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [ShiftSchedule_xpoView] AS
	SELECT
		[ShiftCode],
		[Session1TimeIN],
		[Session1TimeOUT],
		[Session2TimeIN],
		[Session2TimeOUT],
		[Remarks],
		[OptimisticLockField],
		[GCRecord]
	FROM [ShiftSchedule]
GO
CREATE PROCEDURE [sp_ShiftSchedule_xpoView_insert]
	@ShiftCode nvarchar(2),
	@Session1TimeIN datetime,
	@Session1TimeOUT datetime,
	@Session2TimeIN datetime,
	@Session2TimeOUT datetime,
	@Remarks nvarchar(100),
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [ShiftSchedule](
			[ShiftCode],
			[Session1TimeIN],
			[Session1TimeOUT],
			[Session2TimeIN],
			[Session2TimeOUT],
			[Remarks],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@ShiftCode,
			@Session1TimeIN,
			@Session1TimeOUT,
			@Session2TimeIN,
			@Session2TimeOUT,
			@Remarks,
			@OptimisticLockField,
			@GCRecord
		);
	END TRY
	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(4000);
		DECLARE @ErrorSeverity INT;
		DECLARE @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(),
			@ErrorSeverity = ERROR_SEVERITY(),
			@ErrorState = ERROR_STATE();
		RAISERROR(
			@ErrorMessage,
			@ErrorSeverity,
			@ErrorState
		);
	END CATCH
END
GO
CREATE PROCEDURE [sp_ShiftSchedule_xpoView_update]
	@ShiftCode nvarchar(2),
	@old_Session1TimeIN datetime,
	@Session1TimeIN datetime,
	@old_Session1TimeOUT datetime,
	@Session1TimeOUT datetime,
	@old_Session2TimeIN datetime,
	@Session2TimeIN datetime,
	@old_Session2TimeOUT datetime,
	@Session2TimeOUT datetime,
	@old_Remarks nvarchar(100),
	@Remarks nvarchar(100),
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [ShiftSchedule] SET
		[Session1TimeIN]=@Session1TimeIN,
		[Session1TimeOUT]=@Session1TimeOUT,
		[Session2TimeIN]=@Session2TimeIN,
		[Session2TimeOUT]=@Session2TimeOUT,
		[Remarks]=@Remarks,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[ShiftCode] = @ShiftCode
GO
CREATE PROCEDURE [sp_ShiftSchedule_xpoView_delete]
	@ShiftCode nvarchar(2),
	@old_Session1TimeIN datetime,
	@old_Session1TimeOUT datetime,
	@old_Session2TimeIN datetime,
	@old_Session2TimeOUT datetime,
	@old_Remarks nvarchar(100),
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [ShiftSchedule] WHERE
		[ShiftCode] = @ShiftCode
GO
CREATE TRIGGER [t_ShiftSchedule_xpoView_insert]
ON [ShiftSchedule_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[ShiftCode],
			[Session1TimeIN],
			[Session1TimeOUT],
			[Session2TimeIN],
			[Session2TimeOUT],
			[Remarks],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @ShiftCode nvarchar(2)
	DECLARE @Session1TimeIN datetime
	DECLARE @Session1TimeOUT datetime
	DECLARE @Session2TimeIN datetime
	DECLARE @Session2TimeOUT datetime
	DECLARE @Remarks nvarchar(100)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@ShiftCode,
		@Session1TimeIN,
		@Session1TimeOUT,
		@Session2TimeIN,
		@Session2TimeOUT,
		@Remarks,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_ShiftSchedule_xpoView_insert]
			@ShiftCode,
			@Session1TimeIN,
			@Session1TimeOUT,
			@Session2TimeIN,
			@Session2TimeOUT,
			@Remarks,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@ShiftCode,
			@Session1TimeIN,
			@Session1TimeOUT,
			@Session2TimeIN,
			@Session2TimeOUT,
			@Remarks,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_ShiftSchedule_xpoView_update]
ON [ShiftSchedule_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[ShiftCode],
			d.[Session1TimeIN] as [old_Session1TimeIN],
			i.[Session1TimeIN],
			d.[Session1TimeOUT] as [old_Session1TimeOUT],
			i.[Session1TimeOUT],
			d.[Session2TimeIN] as [old_Session2TimeIN],
			i.[Session2TimeIN],
			d.[Session2TimeOUT] as [old_Session2TimeOUT],
			i.[Session2TimeOUT],
			d.[Remarks] as [old_Remarks],
			i.[Remarks],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[ShiftCode] = d.[ShiftCode]
	OPEN @cur
	DECLARE @ShiftCode nvarchar(2)
	DECLARE @old_Session1TimeIN datetime
	DECLARE @Session1TimeIN datetime
	DECLARE @old_Session1TimeOUT datetime
	DECLARE @Session1TimeOUT datetime
	DECLARE @old_Session2TimeIN datetime
	DECLARE @Session2TimeIN datetime
	DECLARE @old_Session2TimeOUT datetime
	DECLARE @Session2TimeOUT datetime
	DECLARE @old_Remarks nvarchar(100)
	DECLARE @Remarks nvarchar(100)
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@ShiftCode,
		@old_Session1TimeIN,
		@Session1TimeIN,
		@old_Session1TimeOUT,
		@Session1TimeOUT,
		@old_Session2TimeIN,
		@Session2TimeIN,
		@old_Session2TimeOUT,
		@Session2TimeOUT,
		@old_Remarks,
		@Remarks,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_ShiftSchedule_xpoView_update]
			@ShiftCode,
			@old_Session1TimeIN,
			@Session1TimeIN,
			@old_Session1TimeOUT,
			@Session1TimeOUT,
			@old_Session2TimeIN,
			@Session2TimeIN,
			@old_Session2TimeOUT,
			@Session2TimeOUT,
			@old_Remarks,
			@Remarks,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@ShiftCode,
			@old_Session1TimeIN,
			@Session1TimeIN,
			@old_Session1TimeOUT,
			@Session1TimeOUT,
			@old_Session2TimeIN,
			@Session2TimeIN,
			@old_Session2TimeOUT,
			@Session2TimeOUT,
			@old_Remarks,
			@Remarks,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_ShiftSchedule_xpoView_delete]
ON [ShiftSchedule_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[ShiftCode],
			[Session1TimeIN],
			[Session1TimeOUT],
			[Session2TimeIN],
			[Session2TimeOUT],
			[Remarks],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @ShiftCode nvarchar(2)
	DECLARE @Session1TimeIN datetime
	DECLARE @Session1TimeOUT datetime
	DECLARE @Session2TimeIN datetime
	DECLARE @Session2TimeOUT datetime
	DECLARE @Remarks nvarchar(100)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@ShiftCode,
		@Session1TimeIN,
		@Session1TimeOUT,
		@Session2TimeIN,
		@Session2TimeOUT,
		@Remarks,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_ShiftSchedule_xpoView_delete]
			@ShiftCode,
			@Session1TimeIN,
			@Session1TimeOUT,
			@Session2TimeIN,
			@Session2TimeOUT,
			@Remarks,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@ShiftCode,
			@Session1TimeIN,
			@Session1TimeOUT,
			@Session2TimeIN,
			@Session2TimeOUT,
			@Remarks,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO


/*
DROP TRIGGER [t_Employee_xpoView_delete]
GO
DROP TRIGGER [t_Employee_xpoView_update]
GO
DROP TRIGGER [t_Employee_xpoView_insert]
GO
DROP PROCEDURE [sp_Employee_xpoView_delete]
GO
DROP PROCEDURE [sp_Employee_xpoView_update]
GO
DROP PROCEDURE [sp_Employee_xpoView_insert]
GO
DROP VIEW [Employee_xpoView]
GO

DROP TRIGGER [t_JobPosition_xpoView_delete]
GO
DROP TRIGGER [t_JobPosition_xpoView_update]
GO
DROP TRIGGER [t_JobPosition_xpoView_insert]
GO
DROP PROCEDURE [sp_JobPosition_xpoView_delete]
GO
DROP PROCEDURE [sp_JobPosition_xpoView_update]
GO
DROP PROCEDURE [sp_JobPosition_xpoView_insert]
GO
DROP VIEW [JobPosition_xpoView]
GO

DROP TRIGGER [t_Machine_xpoView_delete]
GO
DROP TRIGGER [t_Machine_xpoView_update]
GO
DROP TRIGGER [t_Machine_xpoView_insert]
GO
DROP PROCEDURE [sp_Machine_xpoView_delete]
GO
DROP PROCEDURE [sp_Machine_xpoView_update]
GO
DROP PROCEDURE [sp_Machine_xpoView_insert]
GO
DROP VIEW [Machine_xpoView]
GO

DROP TRIGGER [t_Event_xpoView_delete]
GO
DROP TRIGGER [t_Event_xpoView_update]
GO
DROP TRIGGER [t_Event_xpoView_insert]
GO
DROP PROCEDURE [sp_Event_xpoView_delete]
GO
DROP PROCEDURE [sp_Event_xpoView_update]
GO
DROP PROCEDURE [sp_Event_xpoView_insert]
GO
DROP VIEW [Event_xpoView]
GO

DROP TRIGGER [t_LogType_xpoView_delete]
GO
DROP TRIGGER [t_LogType_xpoView_update]
GO
DROP TRIGGER [t_LogType_xpoView_insert]
GO
DROP PROCEDURE [sp_LogType_xpoView_delete]
GO
DROP PROCEDURE [sp_LogType_xpoView_update]
GO
DROP PROCEDURE [sp_LogType_xpoView_insert]
GO
DROP VIEW [LogType_xpoView]
GO

DROP TRIGGER [t_Template_xpoView_delete]
GO
DROP TRIGGER [t_Template_xpoView_update]
GO
DROP TRIGGER [t_Template_xpoView_insert]
GO
DROP PROCEDURE [sp_Template_xpoView_delete]
GO
DROP PROCEDURE [sp_Template_xpoView_update]
GO
DROP PROCEDURE [sp_Template_xpoView_insert]
GO
DROP VIEW [Template_xpoView]
GO

DROP TRIGGER [t_Template1_xpoView_delete]
GO
DROP TRIGGER [t_Template1_xpoView_update]
GO
DROP TRIGGER [t_Template1_xpoView_insert]
GO
DROP PROCEDURE [sp_Template1_xpoView_delete]
GO
DROP PROCEDURE [sp_Template1_xpoView_update]
GO
DROP PROCEDURE [sp_Template1_xpoView_insert]
GO
DROP VIEW [Template1_xpoView]
GO

DROP TRIGGER [t_User_xpoView_delete]
GO
DROP TRIGGER [t_User_xpoView_update]
GO
DROP TRIGGER [t_User_xpoView_insert]
GO
DROP PROCEDURE [sp_User_xpoView_delete]
GO
DROP PROCEDURE [sp_User_xpoView_update]
GO
DROP PROCEDURE [sp_User_xpoView_insert]
GO
DROP VIEW [User_xpoView]
GO

DROP TRIGGER [t_FilteredTimeLog_xpoView_delete]
GO
DROP TRIGGER [t_FilteredTimeLog_xpoView_update]
GO
DROP TRIGGER [t_FilteredTimeLog_xpoView_insert]
GO
DROP PROCEDURE [sp_FilteredTimeLog_xpoView_delete]
GO
DROP PROCEDURE [sp_FilteredTimeLog_xpoView_update]
GO
DROP PROCEDURE [sp_FilteredTimeLog_xpoView_insert]
GO
DROP VIEW [FilteredTimeLog_xpoView]
GO

DROP TRIGGER [t_UserLog_xpoView_delete]
GO
DROP TRIGGER [t_UserLog_xpoView_update]
GO
DROP TRIGGER [t_UserLog_xpoView_insert]
GO
DROP PROCEDURE [sp_UserLog_xpoView_delete]
GO
DROP PROCEDURE [sp_UserLog_xpoView_update]
GO
DROP PROCEDURE [sp_UserLog_xpoView_insert]
GO
DROP VIEW [UserLog_xpoView]
GO

DROP TRIGGER [t_EnrollData_xpoView_delete]
GO
DROP TRIGGER [t_EnrollData_xpoView_update]
GO
DROP TRIGGER [t_EnrollData_xpoView_insert]
GO
DROP PROCEDURE [sp_EnrollData_xpoView_delete]
GO
DROP PROCEDURE [sp_EnrollData_xpoView_update]
GO
DROP PROCEDURE [sp_EnrollData_xpoView_insert]
GO
DROP VIEW [EnrollData_xpoView]
GO

DROP TRIGGER [t_Office_xpoView_delete]
GO
DROP TRIGGER [t_Office_xpoView_update]
GO
DROP TRIGGER [t_Office_xpoView_insert]
GO
DROP PROCEDURE [sp_Office_xpoView_delete]
GO
DROP PROCEDURE [sp_Office_xpoView_update]
GO
DROP PROCEDURE [sp_Office_xpoView_insert]
GO
DROP VIEW [Office_xpoView]
GO

DROP TRIGGER [t_VerificationMode_xpoView_delete]
GO
DROP TRIGGER [t_VerificationMode_xpoView_update]
GO
DROP TRIGGER [t_VerificationMode_xpoView_insert]
GO
DROP PROCEDURE [sp_VerificationMode_xpoView_delete]
GO
DROP PROCEDURE [sp_VerificationMode_xpoView_update]
GO
DROP PROCEDURE [sp_VerificationMode_xpoView_insert]
GO
DROP VIEW [VerificationMode_xpoView]
GO

DROP TRIGGER [t_VerificationType_xpoView_delete]
GO
DROP TRIGGER [t_VerificationType_xpoView_update]
GO
DROP TRIGGER [t_VerificationType_xpoView_insert]
GO
DROP PROCEDURE [sp_VerificationType_xpoView_delete]
GO
DROP PROCEDURE [sp_VerificationType_xpoView_update]
GO
DROP PROCEDURE [sp_VerificationType_xpoView_insert]
GO
DROP VIEW [VerificationType_xpoView]
GO

DROP TRIGGER [t_DisabledUser_xpoView_delete]
GO
DROP TRIGGER [t_DisabledUser_xpoView_update]
GO
DROP TRIGGER [t_DisabledUser_xpoView_insert]
GO
DROP PROCEDURE [sp_DisabledUser_xpoView_delete]
GO
DROP PROCEDURE [sp_DisabledUser_xpoView_update]
GO
DROP PROCEDURE [sp_DisabledUser_xpoView_insert]
GO
DROP VIEW [DisabledUser_xpoView]
GO

DROP TRIGGER [t_EmployeeView1_xpoView_delete]
GO
DROP TRIGGER [t_EmployeeView1_xpoView_update]
GO
DROP TRIGGER [t_EmployeeView1_xpoView_insert]
GO
DROP PROCEDURE [sp_EmployeeView1_xpoView_delete]
GO
DROP PROCEDURE [sp_EmployeeView1_xpoView_update]
GO
DROP PROCEDURE [sp_EmployeeView1_xpoView_insert]
GO
DROP VIEW [EmployeeView1_xpoView]
GO

DROP TRIGGER [t_ShiftSchedule_xpoView_delete]
GO
DROP TRIGGER [t_ShiftSchedule_xpoView_update]
GO
DROP TRIGGER [t_ShiftSchedule_xpoView_insert]
GO
DROP PROCEDURE [sp_ShiftSchedule_xpoView_delete]
GO
DROP PROCEDURE [sp_ShiftSchedule_xpoView_update]
GO
DROP PROCEDURE [sp_ShiftSchedule_xpoView_insert]
GO
DROP VIEW [ShiftSchedule_xpoView]
GO


*/

