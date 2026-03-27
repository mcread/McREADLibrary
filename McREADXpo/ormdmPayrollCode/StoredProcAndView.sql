
CREATE VIEW [ALOBS_xpoView] AS
	SELECT
		[ALOBS_Id] AS XpoIdentityColumn,
		[Payroll_Id],
		[LGU],
		[ALOBSNo],
		[OfficeCode],
		[Payee],
		[Address],
		[ResponsiblityCenter],
		[AllotmentClass],
		[Amount],
		[RequestedByEmpId],
		[CertifiedByEmpId],
		[OptimisticLockField],
		[GCRecord]
	FROM [ALOBS]
GO
CREATE PROCEDURE [sp_ALOBS_xpoView_insert]
	@XpoIdentityColumn int OUT,
	@Payroll_Id int,
	@LGU nvarchar(50),
	@ALOBSNo nvarchar(10),
	@OfficeCode nvarchar(3),
	@Payee nvarchar(50),
	@Address nvarchar(50),
	@ResponsiblityCenter nvarchar(10),
	@AllotmentClass nvarchar(10),
	@Amount money,
	@RequestedByEmpId int,
	@CertifiedByEmpId int,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [ALOBS](
			[Payroll_Id],
			[LGU],
			[ALOBSNo],
			[OfficeCode],
			[Payee],
			[Address],
			[ResponsiblityCenter],
			[AllotmentClass],
			[Amount],
			[RequestedByEmpId],
			[CertifiedByEmpId],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@Payroll_Id,
			@LGU,
			@ALOBSNo,
			@OfficeCode,
			@Payee,
			@Address,
			@ResponsiblityCenter,
			@AllotmentClass,
			@Amount,
			@RequestedByEmpId,
			@CertifiedByEmpId,
			@OptimisticLockField,
			@GCRecord
		);
		SET @XpoIdentityColumn = SCOPE_IDENTITY();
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
CREATE PROCEDURE [sp_ALOBS_xpoView_update]
	@ALOBS_Id int,
	@old_Payroll_Id int,
	@Payroll_Id int,
	@old_LGU nvarchar(50),
	@LGU nvarchar(50),
	@old_ALOBSNo nvarchar(10),
	@ALOBSNo nvarchar(10),
	@old_OfficeCode nvarchar(3),
	@OfficeCode nvarchar(3),
	@old_Payee nvarchar(50),
	@Payee nvarchar(50),
	@old_Address nvarchar(50),
	@Address nvarchar(50),
	@old_ResponsiblityCenter nvarchar(10),
	@ResponsiblityCenter nvarchar(10),
	@old_AllotmentClass nvarchar(10),
	@AllotmentClass nvarchar(10),
	@old_Amount money,
	@Amount money,
	@old_RequestedByEmpId int,
	@RequestedByEmpId int,
	@old_CertifiedByEmpId int,
	@CertifiedByEmpId int,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [ALOBS] SET
		[Payroll_Id]=@Payroll_Id,
		[LGU]=@LGU,
		[ALOBSNo]=@ALOBSNo,
		[OfficeCode]=@OfficeCode,
		[Payee]=@Payee,
		[Address]=@Address,
		[ResponsiblityCenter]=@ResponsiblityCenter,
		[AllotmentClass]=@AllotmentClass,
		[Amount]=@Amount,
		[RequestedByEmpId]=@RequestedByEmpId,
		[CertifiedByEmpId]=@CertifiedByEmpId,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[ALOBS_Id] = @ALOBS_Id
GO
CREATE PROCEDURE [sp_ALOBS_xpoView_delete]
	@ALOBS_Id int,
	@old_Payroll_Id int,
	@old_LGU nvarchar(50),
	@old_ALOBSNo nvarchar(10),
	@old_OfficeCode nvarchar(3),
	@old_Payee nvarchar(50),
	@old_Address nvarchar(50),
	@old_ResponsiblityCenter nvarchar(10),
	@old_AllotmentClass nvarchar(10),
	@old_Amount money,
	@old_RequestedByEmpId int,
	@old_CertifiedByEmpId int,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [ALOBS] WHERE
		[ALOBS_Id] = @ALOBS_Id
GO
CREATE TRIGGER [t_ALOBS_xpoView_insert]
ON [ALOBS_xpoView]
INSTEAD OF INSERT AS
BEGIN
	RAISERROR('Use sp_ALOBS_xpoView_insert instead', 16, 1, null);
END
GO
CREATE TRIGGER [t_ALOBS_xpoView_update]
ON [ALOBS_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[XpoIdentityColumn],
			d.[Payroll_Id] as [old_Payroll_Id],
			i.[Payroll_Id],
			d.[LGU] as [old_LGU],
			i.[LGU],
			d.[ALOBSNo] as [old_ALOBSNo],
			i.[ALOBSNo],
			d.[OfficeCode] as [old_OfficeCode],
			i.[OfficeCode],
			d.[Payee] as [old_Payee],
			i.[Payee],
			d.[Address] as [old_Address],
			i.[Address],
			d.[ResponsiblityCenter] as [old_ResponsiblityCenter],
			i.[ResponsiblityCenter],
			d.[AllotmentClass] as [old_AllotmentClass],
			i.[AllotmentClass],
			d.[Amount] as [old_Amount],
			i.[Amount],
			d.[RequestedByEmpId] as [old_RequestedByEmpId],
			i.[RequestedByEmpId],
			d.[CertifiedByEmpId] as [old_CertifiedByEmpId],
			i.[CertifiedByEmpId],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[XpoIdentityColumn] = d.[XpoIdentityColumn]
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @old_Payroll_Id int
	DECLARE @Payroll_Id int
	DECLARE @old_LGU nvarchar(50)
	DECLARE @LGU nvarchar(50)
	DECLARE @old_ALOBSNo nvarchar(10)
	DECLARE @ALOBSNo nvarchar(10)
	DECLARE @old_OfficeCode nvarchar(3)
	DECLARE @OfficeCode nvarchar(3)
	DECLARE @old_Payee nvarchar(50)
	DECLARE @Payee nvarchar(50)
	DECLARE @old_Address nvarchar(50)
	DECLARE @Address nvarchar(50)
	DECLARE @old_ResponsiblityCenter nvarchar(10)
	DECLARE @ResponsiblityCenter nvarchar(10)
	DECLARE @old_AllotmentClass nvarchar(10)
	DECLARE @AllotmentClass nvarchar(10)
	DECLARE @old_Amount money
	DECLARE @Amount money
	DECLARE @old_RequestedByEmpId int
	DECLARE @RequestedByEmpId int
	DECLARE @old_CertifiedByEmpId int
	DECLARE @CertifiedByEmpId int
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@old_Payroll_Id,
		@Payroll_Id,
		@old_LGU,
		@LGU,
		@old_ALOBSNo,
		@ALOBSNo,
		@old_OfficeCode,
		@OfficeCode,
		@old_Payee,
		@Payee,
		@old_Address,
		@Address,
		@old_ResponsiblityCenter,
		@ResponsiblityCenter,
		@old_AllotmentClass,
		@AllotmentClass,
		@old_Amount,
		@Amount,
		@old_RequestedByEmpId,
		@RequestedByEmpId,
		@old_CertifiedByEmpId,
		@CertifiedByEmpId,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_ALOBS_xpoView_update]
			@XpoIdentityColumn,
			@old_Payroll_Id,
			@Payroll_Id,
			@old_LGU,
			@LGU,
			@old_ALOBSNo,
			@ALOBSNo,
			@old_OfficeCode,
			@OfficeCode,
			@old_Payee,
			@Payee,
			@old_Address,
			@Address,
			@old_ResponsiblityCenter,
			@ResponsiblityCenter,
			@old_AllotmentClass,
			@AllotmentClass,
			@old_Amount,
			@Amount,
			@old_RequestedByEmpId,
			@RequestedByEmpId,
			@old_CertifiedByEmpId,
			@CertifiedByEmpId,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@old_Payroll_Id,
			@Payroll_Id,
			@old_LGU,
			@LGU,
			@old_ALOBSNo,
			@ALOBSNo,
			@old_OfficeCode,
			@OfficeCode,
			@old_Payee,
			@Payee,
			@old_Address,
			@Address,
			@old_ResponsiblityCenter,
			@ResponsiblityCenter,
			@old_AllotmentClass,
			@AllotmentClass,
			@old_Amount,
			@Amount,
			@old_RequestedByEmpId,
			@RequestedByEmpId,
			@old_CertifiedByEmpId,
			@CertifiedByEmpId,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_ALOBS_xpoView_delete]
ON [ALOBS_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[XpoIdentityColumn],
			[Payroll_Id],
			[LGU],
			[ALOBSNo],
			[OfficeCode],
			[Payee],
			[Address],
			[ResponsiblityCenter],
			[AllotmentClass],
			[Amount],
			[RequestedByEmpId],
			[CertifiedByEmpId],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @Payroll_Id int
	DECLARE @LGU nvarchar(50)
	DECLARE @ALOBSNo nvarchar(10)
	DECLARE @OfficeCode nvarchar(3)
	DECLARE @Payee nvarchar(50)
	DECLARE @Address nvarchar(50)
	DECLARE @ResponsiblityCenter nvarchar(10)
	DECLARE @AllotmentClass nvarchar(10)
	DECLARE @Amount money
	DECLARE @RequestedByEmpId int
	DECLARE @CertifiedByEmpId int
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@Payroll_Id,
		@LGU,
		@ALOBSNo,
		@OfficeCode,
		@Payee,
		@Address,
		@ResponsiblityCenter,
		@AllotmentClass,
		@Amount,
		@RequestedByEmpId,
		@CertifiedByEmpId,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_ALOBS_xpoView_delete]
			@XpoIdentityColumn,
			@Payroll_Id,
			@LGU,
			@ALOBSNo,
			@OfficeCode,
			@Payee,
			@Address,
			@ResponsiblityCenter,
			@AllotmentClass,
			@Amount,
			@RequestedByEmpId,
			@CertifiedByEmpId,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@Payroll_Id,
			@LGU,
			@ALOBSNo,
			@OfficeCode,
			@Payee,
			@Address,
			@ResponsiblityCenter,
			@AllotmentClass,
			@Amount,
			@RequestedByEmpId,
			@CertifiedByEmpId,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [ALOBSDetail_xpoView] AS
	SELECT
		[ALOBSDetail_Id] AS XpoIdentityColumn,
		[ALOBS_Id],
		[AccountCode],
		[Amount],
		[OptimisticLockField],
		[GCRecord]
	FROM [ALOBSDetail]
GO
CREATE PROCEDURE [sp_ALOBSDetail_xpoView_insert]
	@XpoIdentityColumn int OUT,
	@ALOBS_Id int,
	@AccountCode nvarchar(3),
	@Amount money,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [ALOBSDetail](
			[ALOBS_Id],
			[AccountCode],
			[Amount],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@ALOBS_Id,
			@AccountCode,
			@Amount,
			@OptimisticLockField,
			@GCRecord
		);
		SET @XpoIdentityColumn = SCOPE_IDENTITY();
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
CREATE PROCEDURE [sp_ALOBSDetail_xpoView_update]
	@ALOBSDetail_Id int,
	@old_ALOBS_Id int,
	@ALOBS_Id int,
	@old_AccountCode nvarchar(3),
	@AccountCode nvarchar(3),
	@old_Amount money,
	@Amount money,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [ALOBSDetail] SET
		[ALOBS_Id]=@ALOBS_Id,
		[AccountCode]=@AccountCode,
		[Amount]=@Amount,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[ALOBSDetail_Id] = @ALOBSDetail_Id
GO
CREATE PROCEDURE [sp_ALOBSDetail_xpoView_delete]
	@ALOBSDetail_Id int,
	@old_ALOBS_Id int,
	@old_AccountCode nvarchar(3),
	@old_Amount money,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [ALOBSDetail] WHERE
		[ALOBSDetail_Id] = @ALOBSDetail_Id
GO
CREATE TRIGGER [t_ALOBSDetail_xpoView_insert]
ON [ALOBSDetail_xpoView]
INSTEAD OF INSERT AS
BEGIN
	RAISERROR('Use sp_ALOBSDetail_xpoView_insert instead', 16, 1, null);
END
GO
CREATE TRIGGER [t_ALOBSDetail_xpoView_update]
ON [ALOBSDetail_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[XpoIdentityColumn],
			d.[ALOBS_Id] as [old_ALOBS_Id],
			i.[ALOBS_Id],
			d.[AccountCode] as [old_AccountCode],
			i.[AccountCode],
			d.[Amount] as [old_Amount],
			i.[Amount],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[XpoIdentityColumn] = d.[XpoIdentityColumn]
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @old_ALOBS_Id int
	DECLARE @ALOBS_Id int
	DECLARE @old_AccountCode nvarchar(3)
	DECLARE @AccountCode nvarchar(3)
	DECLARE @old_Amount money
	DECLARE @Amount money
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@old_ALOBS_Id,
		@ALOBS_Id,
		@old_AccountCode,
		@AccountCode,
		@old_Amount,
		@Amount,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_ALOBSDetail_xpoView_update]
			@XpoIdentityColumn,
			@old_ALOBS_Id,
			@ALOBS_Id,
			@old_AccountCode,
			@AccountCode,
			@old_Amount,
			@Amount,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@old_ALOBS_Id,
			@ALOBS_Id,
			@old_AccountCode,
			@AccountCode,
			@old_Amount,
			@Amount,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_ALOBSDetail_xpoView_delete]
ON [ALOBSDetail_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[XpoIdentityColumn],
			[ALOBS_Id],
			[AccountCode],
			[Amount],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @ALOBS_Id int
	DECLARE @AccountCode nvarchar(3)
	DECLARE @Amount money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@ALOBS_Id,
		@AccountCode,
		@Amount,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_ALOBSDetail_xpoView_delete]
			@XpoIdentityColumn,
			@ALOBS_Id,
			@AccountCode,
			@Amount,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@ALOBS_Id,
			@AccountCode,
			@Amount,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [Deduction_xpoView] AS
	SELECT
		[Record_Id],
		[Employee_Id],
		[Deduction_Id],
		[Amount_Billed],
		[Amount_Deducted],
		[Amount_Balance],
		[IsExcluded],
		[IsEditProtected],
		[OptimisticLockField],
		[GCRecord]
	FROM [Deduction]
GO
CREATE PROCEDURE [sp_Deduction_xpoView_insert]
	@Record_Id int,
	@Employee_Id int,
	@Deduction_Id nvarchar(20),
	@Amount_Billed money,
	@Amount_Deducted money,
	@Amount_Balance money,
	@IsExcluded bit,
	@IsEditProtected bit,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [Deduction](
			[Record_Id],
			[Employee_Id],
			[Deduction_Id],
			[Amount_Billed],
			[Amount_Deducted],
			[Amount_Balance],
			[IsExcluded],
			[IsEditProtected],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@Record_Id,
			@Employee_Id,
			@Deduction_Id,
			@Amount_Billed,
			@Amount_Deducted,
			@Amount_Balance,
			@IsExcluded,
			@IsEditProtected,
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
CREATE PROCEDURE [sp_Deduction_xpoView_update]
	@Employee_Id int,
	@Deduction_Id nvarchar(20),
	@old_Record_Id int,
	@Record_Id int,
	@old_Amount_Billed money,
	@Amount_Billed money,
	@old_Amount_Deducted money,
	@Amount_Deducted money,
	@old_Amount_Balance money,
	@Amount_Balance money,
	@old_IsExcluded bit,
	@IsExcluded bit,
	@old_IsEditProtected bit,
	@IsEditProtected bit,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [Deduction] SET
		[Record_Id]=@Record_Id,
		[Amount_Billed]=@Amount_Billed,
		[Amount_Deducted]=@Amount_Deducted,
		[Amount_Balance]=@Amount_Balance,
		[IsExcluded]=@IsExcluded,
		[IsEditProtected]=@IsEditProtected,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[Employee_Id] = @Employee_Id AND
		[Deduction_Id] = @Deduction_Id
GO
CREATE PROCEDURE [sp_Deduction_xpoView_delete]
	@Employee_Id int,
	@Deduction_Id nvarchar(20),
	@old_Record_Id int,
	@old_Amount_Billed money,
	@old_Amount_Deducted money,
	@old_Amount_Balance money,
	@old_IsExcluded bit,
	@old_IsEditProtected bit,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [Deduction] WHERE
		[Employee_Id] = @Employee_Id AND
		[Deduction_Id] = @Deduction_Id
GO
CREATE TRIGGER [t_Deduction_xpoView_insert]
ON [Deduction_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[Record_Id],
			[Employee_Id],
			[Deduction_Id],
			[Amount_Billed],
			[Amount_Deducted],
			[Amount_Balance],
			[IsExcluded],
			[IsEditProtected],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @Record_Id int
	DECLARE @Employee_Id int
	DECLARE @Deduction_Id nvarchar(20)
	DECLARE @Amount_Billed money
	DECLARE @Amount_Deducted money
	DECLARE @Amount_Balance money
	DECLARE @IsExcluded bit
	DECLARE @IsEditProtected bit
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Record_Id,
		@Employee_Id,
		@Deduction_Id,
		@Amount_Billed,
		@Amount_Deducted,
		@Amount_Balance,
		@IsExcluded,
		@IsEditProtected,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Deduction_xpoView_insert]
			@Record_Id,
			@Employee_Id,
			@Deduction_Id,
			@Amount_Billed,
			@Amount_Deducted,
			@Amount_Balance,
			@IsExcluded,
			@IsEditProtected,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Record_Id,
			@Employee_Id,
			@Deduction_Id,
			@Amount_Billed,
			@Amount_Deducted,
			@Amount_Balance,
			@IsExcluded,
			@IsEditProtected,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_Deduction_xpoView_update]
ON [Deduction_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[Employee_Id],
			i.[Deduction_Id],
			d.[Record_Id] as [old_Record_Id],
			i.[Record_Id],
			d.[Amount_Billed] as [old_Amount_Billed],
			i.[Amount_Billed],
			d.[Amount_Deducted] as [old_Amount_Deducted],
			i.[Amount_Deducted],
			d.[Amount_Balance] as [old_Amount_Balance],
			i.[Amount_Balance],
			d.[IsExcluded] as [old_IsExcluded],
			i.[IsExcluded],
			d.[IsEditProtected] as [old_IsEditProtected],
			i.[IsEditProtected],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[Employee_Id] = d.[Employee_Id] AND
				i.[Deduction_Id] = d.[Deduction_Id]
	OPEN @cur
	DECLARE @Employee_Id int
	DECLARE @Deduction_Id nvarchar(20)
	DECLARE @old_Record_Id int
	DECLARE @Record_Id int
	DECLARE @old_Amount_Billed money
	DECLARE @Amount_Billed money
	DECLARE @old_Amount_Deducted money
	DECLARE @Amount_Deducted money
	DECLARE @old_Amount_Balance money
	DECLARE @Amount_Balance money
	DECLARE @old_IsExcluded bit
	DECLARE @IsExcluded bit
	DECLARE @old_IsEditProtected bit
	DECLARE @IsEditProtected bit
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Employee_Id,
		@Deduction_Id,
		@old_Record_Id,
		@Record_Id,
		@old_Amount_Billed,
		@Amount_Billed,
		@old_Amount_Deducted,
		@Amount_Deducted,
		@old_Amount_Balance,
		@Amount_Balance,
		@old_IsExcluded,
		@IsExcluded,
		@old_IsEditProtected,
		@IsEditProtected,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Deduction_xpoView_update]
			@Employee_Id,
			@Deduction_Id,
			@old_Record_Id,
			@Record_Id,
			@old_Amount_Billed,
			@Amount_Billed,
			@old_Amount_Deducted,
			@Amount_Deducted,
			@old_Amount_Balance,
			@Amount_Balance,
			@old_IsExcluded,
			@IsExcluded,
			@old_IsEditProtected,
			@IsEditProtected,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Employee_Id,
			@Deduction_Id,
			@old_Record_Id,
			@Record_Id,
			@old_Amount_Billed,
			@Amount_Billed,
			@old_Amount_Deducted,
			@Amount_Deducted,
			@old_Amount_Balance,
			@Amount_Balance,
			@old_IsExcluded,
			@IsExcluded,
			@old_IsEditProtected,
			@IsEditProtected,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_Deduction_xpoView_delete]
ON [Deduction_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[Record_Id],
			[Employee_Id],
			[Deduction_Id],
			[Amount_Billed],
			[Amount_Deducted],
			[Amount_Balance],
			[IsExcluded],
			[IsEditProtected],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @Record_Id int
	DECLARE @Employee_Id int
	DECLARE @Deduction_Id nvarchar(20)
	DECLARE @Amount_Billed money
	DECLARE @Amount_Deducted money
	DECLARE @Amount_Balance money
	DECLARE @IsExcluded bit
	DECLARE @IsEditProtected bit
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Record_Id,
		@Employee_Id,
		@Deduction_Id,
		@Amount_Billed,
		@Amount_Deducted,
		@Amount_Balance,
		@IsExcluded,
		@IsEditProtected,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Deduction_xpoView_delete]
			@Employee_Id,
			@Deduction_Id,
			@Record_Id,
			@Amount_Billed,
			@Amount_Deducted,
			@Amount_Balance,
			@IsExcluded,
			@IsEditProtected,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Record_Id,
			@Employee_Id,
			@Deduction_Id,
			@Amount_Billed,
			@Amount_Deducted,
			@Amount_Balance,
			@IsExcluded,
			@IsEditProtected,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [DeductionAdjustment_xpoView] AS
	SELECT
		[DeductionAdjustmentId] AS XpoIdentityColumn,
		[PayrollId],
		[Deduction_Id],
		[TransDate],
		[Employee_Id],
		[Debit],
		[Credit],
		[Remarks],
		[EncodedBy],
		[TransId],
		[OptimisticLockField],
		[GCRecord]
	FROM [DeductionAdjustment]
GO
CREATE PROCEDURE [sp_DeductionAdjustment_xpoView_insert]
	@XpoIdentityColumn int OUT,
	@PayrollId int,
	@Deduction_Id nvarchar(20),
	@TransDate datetime,
	@Employee_Id int,
	@Debit money,
	@Credit money,
	@Remarks nvarchar(150),
	@EncodedBy int,
	@TransId int,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [DeductionAdjustment](
			[PayrollId],
			[Deduction_Id],
			[TransDate],
			[Employee_Id],
			[Debit],
			[Credit],
			[Remarks],
			[EncodedBy],
			[TransId],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@PayrollId,
			@Deduction_Id,
			@TransDate,
			@Employee_Id,
			@Debit,
			@Credit,
			@Remarks,
			@EncodedBy,
			@TransId,
			@OptimisticLockField,
			@GCRecord
		);
		SET @XpoIdentityColumn = SCOPE_IDENTITY();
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
CREATE PROCEDURE [sp_DeductionAdjustment_xpoView_update]
	@DeductionAdjustmentId int,
	@old_PayrollId int,
	@PayrollId int,
	@old_Deduction_Id nvarchar(20),
	@Deduction_Id nvarchar(20),
	@old_TransDate datetime,
	@TransDate datetime,
	@old_Employee_Id int,
	@Employee_Id int,
	@old_Debit money,
	@Debit money,
	@old_Credit money,
	@Credit money,
	@old_Remarks nvarchar(150),
	@Remarks nvarchar(150),
	@old_EncodedBy int,
	@EncodedBy int,
	@old_TransId int,
	@TransId int,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [DeductionAdjustment] SET
		[PayrollId]=@PayrollId,
		[Deduction_Id]=@Deduction_Id,
		[TransDate]=@TransDate,
		[Employee_Id]=@Employee_Id,
		[Debit]=@Debit,
		[Credit]=@Credit,
		[Remarks]=@Remarks,
		[EncodedBy]=@EncodedBy,
		[TransId]=@TransId,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[DeductionAdjustmentId] = @DeductionAdjustmentId
GO
CREATE PROCEDURE [sp_DeductionAdjustment_xpoView_delete]
	@DeductionAdjustmentId int,
	@old_PayrollId int,
	@old_Deduction_Id nvarchar(20),
	@old_TransDate datetime,
	@old_Employee_Id int,
	@old_Debit money,
	@old_Credit money,
	@old_Remarks nvarchar(150),
	@old_EncodedBy int,
	@old_TransId int,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [DeductionAdjustment] WHERE
		[DeductionAdjustmentId] = @DeductionAdjustmentId
GO
CREATE TRIGGER [t_DeductionAdjustment_xpoView_insert]
ON [DeductionAdjustment_xpoView]
INSTEAD OF INSERT AS
BEGIN
	RAISERROR('Use sp_DeductionAdjustment_xpoView_insert instead', 16, 1, null);
END
GO
CREATE TRIGGER [t_DeductionAdjustment_xpoView_update]
ON [DeductionAdjustment_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[XpoIdentityColumn],
			d.[PayrollId] as [old_PayrollId],
			i.[PayrollId],
			d.[Deduction_Id] as [old_Deduction_Id],
			i.[Deduction_Id],
			d.[TransDate] as [old_TransDate],
			i.[TransDate],
			d.[Employee_Id] as [old_Employee_Id],
			i.[Employee_Id],
			d.[Debit] as [old_Debit],
			i.[Debit],
			d.[Credit] as [old_Credit],
			i.[Credit],
			d.[Remarks] as [old_Remarks],
			i.[Remarks],
			d.[EncodedBy] as [old_EncodedBy],
			i.[EncodedBy],
			d.[TransId] as [old_TransId],
			i.[TransId],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[XpoIdentityColumn] = d.[XpoIdentityColumn]
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @old_PayrollId int
	DECLARE @PayrollId int
	DECLARE @old_Deduction_Id nvarchar(20)
	DECLARE @Deduction_Id nvarchar(20)
	DECLARE @old_TransDate datetime
	DECLARE @TransDate datetime
	DECLARE @old_Employee_Id int
	DECLARE @Employee_Id int
	DECLARE @old_Debit money
	DECLARE @Debit money
	DECLARE @old_Credit money
	DECLARE @Credit money
	DECLARE @old_Remarks nvarchar(150)
	DECLARE @Remarks nvarchar(150)
	DECLARE @old_EncodedBy int
	DECLARE @EncodedBy int
	DECLARE @old_TransId int
	DECLARE @TransId int
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@old_PayrollId,
		@PayrollId,
		@old_Deduction_Id,
		@Deduction_Id,
		@old_TransDate,
		@TransDate,
		@old_Employee_Id,
		@Employee_Id,
		@old_Debit,
		@Debit,
		@old_Credit,
		@Credit,
		@old_Remarks,
		@Remarks,
		@old_EncodedBy,
		@EncodedBy,
		@old_TransId,
		@TransId,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_DeductionAdjustment_xpoView_update]
			@XpoIdentityColumn,
			@old_PayrollId,
			@PayrollId,
			@old_Deduction_Id,
			@Deduction_Id,
			@old_TransDate,
			@TransDate,
			@old_Employee_Id,
			@Employee_Id,
			@old_Debit,
			@Debit,
			@old_Credit,
			@Credit,
			@old_Remarks,
			@Remarks,
			@old_EncodedBy,
			@EncodedBy,
			@old_TransId,
			@TransId,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@old_PayrollId,
			@PayrollId,
			@old_Deduction_Id,
			@Deduction_Id,
			@old_TransDate,
			@TransDate,
			@old_Employee_Id,
			@Employee_Id,
			@old_Debit,
			@Debit,
			@old_Credit,
			@Credit,
			@old_Remarks,
			@Remarks,
			@old_EncodedBy,
			@EncodedBy,
			@old_TransId,
			@TransId,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_DeductionAdjustment_xpoView_delete]
ON [DeductionAdjustment_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[XpoIdentityColumn],
			[PayrollId],
			[Deduction_Id],
			[TransDate],
			[Employee_Id],
			[Debit],
			[Credit],
			[Remarks],
			[EncodedBy],
			[TransId],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @PayrollId int
	DECLARE @Deduction_Id nvarchar(20)
	DECLARE @TransDate datetime
	DECLARE @Employee_Id int
	DECLARE @Debit money
	DECLARE @Credit money
	DECLARE @Remarks nvarchar(150)
	DECLARE @EncodedBy int
	DECLARE @TransId int
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@PayrollId,
		@Deduction_Id,
		@TransDate,
		@Employee_Id,
		@Debit,
		@Credit,
		@Remarks,
		@EncodedBy,
		@TransId,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_DeductionAdjustment_xpoView_delete]
			@XpoIdentityColumn,
			@PayrollId,
			@Deduction_Id,
			@TransDate,
			@Employee_Id,
			@Debit,
			@Credit,
			@Remarks,
			@EncodedBy,
			@TransId,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@PayrollId,
			@Deduction_Id,
			@TransDate,
			@Employee_Id,
			@Debit,
			@Credit,
			@Remarks,
			@EncodedBy,
			@TransId,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [DeductionAuthorization_xpoView] AS
	SELECT
		[Authorization_Id] AS XpoIdentityColumn,
		[Employee_Id],
		[Deduction_Id],
		[TotalAmount],
		[AmortizationAmount],
		[TotalPaid],
		[Balance],
		[Payroll_Id],
		[NumberOfPayment],
		[OptimisticLockField],
		[GCRecord]
	FROM [DeductionAuthorization]
GO
CREATE PROCEDURE [sp_DeductionAuthorization_xpoView_insert]
	@XpoIdentityColumn int OUT,
	@Employee_Id int = null,
	@Deduction_Id nvarchar(20) = null,
	@TotalAmount money,
	@AmortizationAmount money,
	@TotalPaid money,
	@Balance money,
	@Payroll_Id int,
	@NumberOfPayment int,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [DeductionAuthorization](
			[Employee_Id],
			[Deduction_Id],
			[TotalAmount],
			[AmortizationAmount],
			[TotalPaid],
			[Balance],
			[Payroll_Id],
			[NumberOfPayment],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@Employee_Id,
			@Deduction_Id,
			@TotalAmount,
			@AmortizationAmount,
			@TotalPaid,
			@Balance,
			@Payroll_Id,
			@NumberOfPayment,
			@OptimisticLockField,
			@GCRecord
		);
		SET @XpoIdentityColumn = SCOPE_IDENTITY();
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
CREATE PROCEDURE [sp_DeductionAuthorization_xpoView_update]
	@Authorization_Id int,
	@old_Employee_Id int,
	@Employee_Id int,
	@old_Deduction_Id nvarchar(20),
	@Deduction_Id nvarchar(20),
	@old_TotalAmount money,
	@TotalAmount money,
	@old_AmortizationAmount money,
	@AmortizationAmount money,
	@old_TotalPaid money,
	@TotalPaid money,
	@old_Balance money,
	@Balance money,
	@old_Payroll_Id int,
	@Payroll_Id int,
	@old_NumberOfPayment int,
	@NumberOfPayment int,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [DeductionAuthorization] SET
		[Employee_Id]=@Employee_Id,
		[Deduction_Id]=@Deduction_Id,
		[TotalAmount]=@TotalAmount,
		[AmortizationAmount]=@AmortizationAmount,
		[TotalPaid]=@TotalPaid,
		[Balance]=@Balance,
		[Payroll_Id]=@Payroll_Id,
		[NumberOfPayment]=@NumberOfPayment,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[Authorization_Id] = @Authorization_Id
GO
CREATE PROCEDURE [sp_DeductionAuthorization_xpoView_delete]
	@Authorization_Id int,
	@old_Employee_Id int,
	@old_Deduction_Id nvarchar(20),
	@old_TotalAmount money,
	@old_AmortizationAmount money,
	@old_TotalPaid money,
	@old_Balance money,
	@old_Payroll_Id int,
	@old_NumberOfPayment int,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [DeductionAuthorization] WHERE
		[Authorization_Id] = @Authorization_Id
GO
CREATE TRIGGER [t_DeductionAuthorization_xpoView_insert]
ON [DeductionAuthorization_xpoView]
INSTEAD OF INSERT AS
BEGIN
	RAISERROR('Use sp_DeductionAuthorization_xpoView_insert instead', 16, 1, null);
END
GO
CREATE TRIGGER [t_DeductionAuthorization_xpoView_update]
ON [DeductionAuthorization_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[XpoIdentityColumn],
			d.[Employee_Id] as [old_Employee_Id],
			i.[Employee_Id],
			d.[Deduction_Id] as [old_Deduction_Id],
			i.[Deduction_Id],
			d.[TotalAmount] as [old_TotalAmount],
			i.[TotalAmount],
			d.[AmortizationAmount] as [old_AmortizationAmount],
			i.[AmortizationAmount],
			d.[TotalPaid] as [old_TotalPaid],
			i.[TotalPaid],
			d.[Balance] as [old_Balance],
			i.[Balance],
			d.[Payroll_Id] as [old_Payroll_Id],
			i.[Payroll_Id],
			d.[NumberOfPayment] as [old_NumberOfPayment],
			i.[NumberOfPayment],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[XpoIdentityColumn] = d.[XpoIdentityColumn]
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @old_Employee_Id int
	DECLARE @Employee_Id int
	DECLARE @old_Deduction_Id nvarchar(20)
	DECLARE @Deduction_Id nvarchar(20)
	DECLARE @old_TotalAmount money
	DECLARE @TotalAmount money
	DECLARE @old_AmortizationAmount money
	DECLARE @AmortizationAmount money
	DECLARE @old_TotalPaid money
	DECLARE @TotalPaid money
	DECLARE @old_Balance money
	DECLARE @Balance money
	DECLARE @old_Payroll_Id int
	DECLARE @Payroll_Id int
	DECLARE @old_NumberOfPayment int
	DECLARE @NumberOfPayment int
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@old_Employee_Id,
		@Employee_Id,
		@old_Deduction_Id,
		@Deduction_Id,
		@old_TotalAmount,
		@TotalAmount,
		@old_AmortizationAmount,
		@AmortizationAmount,
		@old_TotalPaid,
		@TotalPaid,
		@old_Balance,
		@Balance,
		@old_Payroll_Id,
		@Payroll_Id,
		@old_NumberOfPayment,
		@NumberOfPayment,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_DeductionAuthorization_xpoView_update]
			@XpoIdentityColumn,
			@old_Employee_Id,
			@Employee_Id,
			@old_Deduction_Id,
			@Deduction_Id,
			@old_TotalAmount,
			@TotalAmount,
			@old_AmortizationAmount,
			@AmortizationAmount,
			@old_TotalPaid,
			@TotalPaid,
			@old_Balance,
			@Balance,
			@old_Payroll_Id,
			@Payroll_Id,
			@old_NumberOfPayment,
			@NumberOfPayment,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@old_Employee_Id,
			@Employee_Id,
			@old_Deduction_Id,
			@Deduction_Id,
			@old_TotalAmount,
			@TotalAmount,
			@old_AmortizationAmount,
			@AmortizationAmount,
			@old_TotalPaid,
			@TotalPaid,
			@old_Balance,
			@Balance,
			@old_Payroll_Id,
			@Payroll_Id,
			@old_NumberOfPayment,
			@NumberOfPayment,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_DeductionAuthorization_xpoView_delete]
ON [DeductionAuthorization_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[XpoIdentityColumn],
			[Employee_Id],
			[Deduction_Id],
			[TotalAmount],
			[AmortizationAmount],
			[TotalPaid],
			[Balance],
			[Payroll_Id],
			[NumberOfPayment],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @Employee_Id int
	DECLARE @Deduction_Id nvarchar(20)
	DECLARE @TotalAmount money
	DECLARE @AmortizationAmount money
	DECLARE @TotalPaid money
	DECLARE @Balance money
	DECLARE @Payroll_Id int
	DECLARE @NumberOfPayment int
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@Employee_Id,
		@Deduction_Id,
		@TotalAmount,
		@AmortizationAmount,
		@TotalPaid,
		@Balance,
		@Payroll_Id,
		@NumberOfPayment,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_DeductionAuthorization_xpoView_delete]
			@XpoIdentityColumn,
			@Employee_Id,
			@Deduction_Id,
			@TotalAmount,
			@AmortizationAmount,
			@TotalPaid,
			@Balance,
			@Payroll_Id,
			@NumberOfPayment,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@Employee_Id,
			@Deduction_Id,
			@TotalAmount,
			@AmortizationAmount,
			@TotalPaid,
			@Balance,
			@Payroll_Id,
			@NumberOfPayment,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [DeductionCategory_xpoView] AS
	SELECT
		[DeductCategory],
		[SortOrder],
		[OptimisticLockField],
		[GCRecord]
	FROM [DeductionCategory]
GO
CREATE PROCEDURE [sp_DeductionCategory_xpoView_insert]
	@DeductCategory nvarchar(50),
	@SortOrder tinyint,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [DeductionCategory](
			[DeductCategory],
			[SortOrder],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@DeductCategory,
			@SortOrder,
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
CREATE PROCEDURE [sp_DeductionCategory_xpoView_update]
	@DeductCategory nvarchar(50),
	@old_SortOrder tinyint,
	@SortOrder tinyint,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [DeductionCategory] SET
		[SortOrder]=@SortOrder,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[DeductCategory] = @DeductCategory
GO
CREATE PROCEDURE [sp_DeductionCategory_xpoView_delete]
	@DeductCategory nvarchar(50),
	@old_SortOrder tinyint,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [DeductionCategory] WHERE
		[DeductCategory] = @DeductCategory
GO
CREATE TRIGGER [t_DeductionCategory_xpoView_insert]
ON [DeductionCategory_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[DeductCategory],
			[SortOrder],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @DeductCategory nvarchar(50)
	DECLARE @SortOrder tinyint
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@DeductCategory,
		@SortOrder,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_DeductionCategory_xpoView_insert]
			@DeductCategory,
			@SortOrder,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@DeductCategory,
			@SortOrder,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_DeductionCategory_xpoView_update]
ON [DeductionCategory_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[DeductCategory],
			d.[SortOrder] as [old_SortOrder],
			i.[SortOrder],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[DeductCategory] = d.[DeductCategory]
	OPEN @cur
	DECLARE @DeductCategory nvarchar(50)
	DECLARE @old_SortOrder tinyint
	DECLARE @SortOrder tinyint
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@DeductCategory,
		@old_SortOrder,
		@SortOrder,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_DeductionCategory_xpoView_update]
			@DeductCategory,
			@old_SortOrder,
			@SortOrder,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@DeductCategory,
			@old_SortOrder,
			@SortOrder,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_DeductionCategory_xpoView_delete]
ON [DeductionCategory_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[DeductCategory],
			[SortOrder],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @DeductCategory nvarchar(50)
	DECLARE @SortOrder tinyint
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@DeductCategory,
		@SortOrder,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_DeductionCategory_xpoView_delete]
			@DeductCategory,
			@SortOrder,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@DeductCategory,
			@SortOrder,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [DeductionJournal_xpoView] AS
	SELECT
		[DJournal_ID] AS XpoIdentityColumn,
		[PJournal_ID],
		[Employee_ID],
		[Payroll_ID],
		[Deduction_ID],
		[Amount],
		[OptimisticLockField],
		[GCRecord]
	FROM [DeductionJournal]
GO
CREATE PROCEDURE [sp_DeductionJournal_xpoView_insert]
	@XpoIdentityColumn int OUT,
	@PJournal_ID int,
	@Employee_ID int,
	@Payroll_ID int,
	@Deduction_ID nvarchar(20),
	@Amount money,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [DeductionJournal](
			[PJournal_ID],
			[Employee_ID],
			[Payroll_ID],
			[Deduction_ID],
			[Amount],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@PJournal_ID,
			@Employee_ID,
			@Payroll_ID,
			@Deduction_ID,
			@Amount,
			@OptimisticLockField,
			@GCRecord
		);
		SET @XpoIdentityColumn = SCOPE_IDENTITY();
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
CREATE PROCEDURE [sp_DeductionJournal_xpoView_update]
	@DJournal_ID int,
	@old_PJournal_ID int,
	@PJournal_ID int,
	@old_Employee_ID int,
	@Employee_ID int,
	@old_Payroll_ID int,
	@Payroll_ID int,
	@old_Deduction_ID nvarchar(20),
	@Deduction_ID nvarchar(20),
	@old_Amount money,
	@Amount money,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [DeductionJournal] SET
		[PJournal_ID]=@PJournal_ID,
		[Employee_ID]=@Employee_ID,
		[Payroll_ID]=@Payroll_ID,
		[Deduction_ID]=@Deduction_ID,
		[Amount]=@Amount,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[DJournal_ID] = @DJournal_ID
GO
CREATE PROCEDURE [sp_DeductionJournal_xpoView_delete]
	@DJournal_ID int,
	@old_PJournal_ID int,
	@old_Employee_ID int,
	@old_Payroll_ID int,
	@old_Deduction_ID nvarchar(20),
	@old_Amount money,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [DeductionJournal] WHERE
		[DJournal_ID] = @DJournal_ID
GO
CREATE TRIGGER [t_DeductionJournal_xpoView_insert]
ON [DeductionJournal_xpoView]
INSTEAD OF INSERT AS
BEGIN
	RAISERROR('Use sp_DeductionJournal_xpoView_insert instead', 16, 1, null);
END
GO
CREATE TRIGGER [t_DeductionJournal_xpoView_update]
ON [DeductionJournal_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[XpoIdentityColumn],
			d.[PJournal_ID] as [old_PJournal_ID],
			i.[PJournal_ID],
			d.[Employee_ID] as [old_Employee_ID],
			i.[Employee_ID],
			d.[Payroll_ID] as [old_Payroll_ID],
			i.[Payroll_ID],
			d.[Deduction_ID] as [old_Deduction_ID],
			i.[Deduction_ID],
			d.[Amount] as [old_Amount],
			i.[Amount],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[XpoIdentityColumn] = d.[XpoIdentityColumn]
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @old_PJournal_ID int
	DECLARE @PJournal_ID int
	DECLARE @old_Employee_ID int
	DECLARE @Employee_ID int
	DECLARE @old_Payroll_ID int
	DECLARE @Payroll_ID int
	DECLARE @old_Deduction_ID nvarchar(20)
	DECLARE @Deduction_ID nvarchar(20)
	DECLARE @old_Amount money
	DECLARE @Amount money
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@old_PJournal_ID,
		@PJournal_ID,
		@old_Employee_ID,
		@Employee_ID,
		@old_Payroll_ID,
		@Payroll_ID,
		@old_Deduction_ID,
		@Deduction_ID,
		@old_Amount,
		@Amount,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_DeductionJournal_xpoView_update]
			@XpoIdentityColumn,
			@old_PJournal_ID,
			@PJournal_ID,
			@old_Employee_ID,
			@Employee_ID,
			@old_Payroll_ID,
			@Payroll_ID,
			@old_Deduction_ID,
			@Deduction_ID,
			@old_Amount,
			@Amount,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@old_PJournal_ID,
			@PJournal_ID,
			@old_Employee_ID,
			@Employee_ID,
			@old_Payroll_ID,
			@Payroll_ID,
			@old_Deduction_ID,
			@Deduction_ID,
			@old_Amount,
			@Amount,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_DeductionJournal_xpoView_delete]
ON [DeductionJournal_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[XpoIdentityColumn],
			[PJournal_ID],
			[Employee_ID],
			[Payroll_ID],
			[Deduction_ID],
			[Amount],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @PJournal_ID int
	DECLARE @Employee_ID int
	DECLARE @Payroll_ID int
	DECLARE @Deduction_ID nvarchar(20)
	DECLARE @Amount money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@PJournal_ID,
		@Employee_ID,
		@Payroll_ID,
		@Deduction_ID,
		@Amount,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_DeductionJournal_xpoView_delete]
			@XpoIdentityColumn,
			@PJournal_ID,
			@Employee_ID,
			@Payroll_ID,
			@Deduction_ID,
			@Amount,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@PJournal_ID,
			@Employee_ID,
			@Payroll_ID,
			@Deduction_ID,
			@Amount,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [DeductionLedger_xpoView] AS
	SELECT
		[Ledger_Id] AS XpoIdentityColumn,
		[Employee_Id],
		[Deduction_Id],
		[TransactionDate],
		[Debit],
		[Credit],
		[Reference],
		[Payroll_Id],
		[LoanId],
		[LedgerHeaderId],
		[OptimisticLockField],
		[GCRecord]
	FROM [DeductionLedger]
GO
CREATE PROCEDURE [sp_DeductionLedger_xpoView_insert]
	@XpoIdentityColumn int OUT,
	@Employee_Id int = null,
	@Deduction_Id nvarchar(20) = null,
	@TransactionDate datetime,
	@Debit money,
	@Credit money,
	@Reference nvarchar(50),
	@Payroll_Id int,
	@LoanId int,
	@LedgerHeaderId int,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [DeductionLedger](
			[Employee_Id],
			[Deduction_Id],
			[TransactionDate],
			[Debit],
			[Credit],
			[Reference],
			[Payroll_Id],
			[LoanId],
			[LedgerHeaderId],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@Employee_Id,
			@Deduction_Id,
			@TransactionDate,
			@Debit,
			@Credit,
			@Reference,
			@Payroll_Id,
			@LoanId,
			@LedgerHeaderId,
			@OptimisticLockField,
			@GCRecord
		);
		SET @XpoIdentityColumn = SCOPE_IDENTITY();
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
CREATE PROCEDURE [sp_DeductionLedger_xpoView_update]
	@Ledger_Id int,
	@old_Employee_Id int,
	@Employee_Id int,
	@old_Deduction_Id nvarchar(20),
	@Deduction_Id nvarchar(20),
	@old_TransactionDate datetime,
	@TransactionDate datetime,
	@old_Debit money,
	@Debit money,
	@old_Credit money,
	@Credit money,
	@old_Reference nvarchar(50),
	@Reference nvarchar(50),
	@old_Payroll_Id int,
	@Payroll_Id int,
	@old_LoanId int,
	@LoanId int,
	@old_LedgerHeaderId int,
	@LedgerHeaderId int,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [DeductionLedger] SET
		[Employee_Id]=@Employee_Id,
		[Deduction_Id]=@Deduction_Id,
		[TransactionDate]=@TransactionDate,
		[Debit]=@Debit,
		[Credit]=@Credit,
		[Reference]=@Reference,
		[Payroll_Id]=@Payroll_Id,
		[LoanId]=@LoanId,
		[LedgerHeaderId]=@LedgerHeaderId,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[Ledger_Id] = @Ledger_Id
GO
CREATE PROCEDURE [sp_DeductionLedger_xpoView_delete]
	@Ledger_Id int,
	@old_Employee_Id int,
	@old_Deduction_Id nvarchar(20),
	@old_TransactionDate datetime,
	@old_Debit money,
	@old_Credit money,
	@old_Reference nvarchar(50),
	@old_Payroll_Id int,
	@old_LoanId int,
	@old_LedgerHeaderId int,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [DeductionLedger] WHERE
		[Ledger_Id] = @Ledger_Id
GO
CREATE TRIGGER [t_DeductionLedger_xpoView_insert]
ON [DeductionLedger_xpoView]
INSTEAD OF INSERT AS
BEGIN
	RAISERROR('Use sp_DeductionLedger_xpoView_insert instead', 16, 1, null);
END
GO
CREATE TRIGGER [t_DeductionLedger_xpoView_update]
ON [DeductionLedger_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[XpoIdentityColumn],
			d.[Employee_Id] as [old_Employee_Id],
			i.[Employee_Id],
			d.[Deduction_Id] as [old_Deduction_Id],
			i.[Deduction_Id],
			d.[TransactionDate] as [old_TransactionDate],
			i.[TransactionDate],
			d.[Debit] as [old_Debit],
			i.[Debit],
			d.[Credit] as [old_Credit],
			i.[Credit],
			d.[Reference] as [old_Reference],
			i.[Reference],
			d.[Payroll_Id] as [old_Payroll_Id],
			i.[Payroll_Id],
			d.[LoanId] as [old_LoanId],
			i.[LoanId],
			d.[LedgerHeaderId] as [old_LedgerHeaderId],
			i.[LedgerHeaderId],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[XpoIdentityColumn] = d.[XpoIdentityColumn]
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @old_Employee_Id int
	DECLARE @Employee_Id int
	DECLARE @old_Deduction_Id nvarchar(20)
	DECLARE @Deduction_Id nvarchar(20)
	DECLARE @old_TransactionDate datetime
	DECLARE @TransactionDate datetime
	DECLARE @old_Debit money
	DECLARE @Debit money
	DECLARE @old_Credit money
	DECLARE @Credit money
	DECLARE @old_Reference nvarchar(50)
	DECLARE @Reference nvarchar(50)
	DECLARE @old_Payroll_Id int
	DECLARE @Payroll_Id int
	DECLARE @old_LoanId int
	DECLARE @LoanId int
	DECLARE @old_LedgerHeaderId int
	DECLARE @LedgerHeaderId int
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@old_Employee_Id,
		@Employee_Id,
		@old_Deduction_Id,
		@Deduction_Id,
		@old_TransactionDate,
		@TransactionDate,
		@old_Debit,
		@Debit,
		@old_Credit,
		@Credit,
		@old_Reference,
		@Reference,
		@old_Payroll_Id,
		@Payroll_Id,
		@old_LoanId,
		@LoanId,
		@old_LedgerHeaderId,
		@LedgerHeaderId,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_DeductionLedger_xpoView_update]
			@XpoIdentityColumn,
			@old_Employee_Id,
			@Employee_Id,
			@old_Deduction_Id,
			@Deduction_Id,
			@old_TransactionDate,
			@TransactionDate,
			@old_Debit,
			@Debit,
			@old_Credit,
			@Credit,
			@old_Reference,
			@Reference,
			@old_Payroll_Id,
			@Payroll_Id,
			@old_LoanId,
			@LoanId,
			@old_LedgerHeaderId,
			@LedgerHeaderId,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@old_Employee_Id,
			@Employee_Id,
			@old_Deduction_Id,
			@Deduction_Id,
			@old_TransactionDate,
			@TransactionDate,
			@old_Debit,
			@Debit,
			@old_Credit,
			@Credit,
			@old_Reference,
			@Reference,
			@old_Payroll_Id,
			@Payroll_Id,
			@old_LoanId,
			@LoanId,
			@old_LedgerHeaderId,
			@LedgerHeaderId,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_DeductionLedger_xpoView_delete]
ON [DeductionLedger_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[XpoIdentityColumn],
			[Employee_Id],
			[Deduction_Id],
			[TransactionDate],
			[Debit],
			[Credit],
			[Reference],
			[Payroll_Id],
			[LoanId],
			[LedgerHeaderId],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @Employee_Id int
	DECLARE @Deduction_Id nvarchar(20)
	DECLARE @TransactionDate datetime
	DECLARE @Debit money
	DECLARE @Credit money
	DECLARE @Reference nvarchar(50)
	DECLARE @Payroll_Id int
	DECLARE @LoanId int
	DECLARE @LedgerHeaderId int
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@Employee_Id,
		@Deduction_Id,
		@TransactionDate,
		@Debit,
		@Credit,
		@Reference,
		@Payroll_Id,
		@LoanId,
		@LedgerHeaderId,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_DeductionLedger_xpoView_delete]
			@XpoIdentityColumn,
			@Employee_Id,
			@Deduction_Id,
			@TransactionDate,
			@Debit,
			@Credit,
			@Reference,
			@Payroll_Id,
			@LoanId,
			@LedgerHeaderId,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@Employee_Id,
			@Deduction_Id,
			@TransactionDate,
			@Debit,
			@Credit,
			@Reference,
			@Payroll_Id,
			@LoanId,
			@LedgerHeaderId,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [DeductionLedgerHeader_xpoView] AS
	SELECT
		[LedgerHeaderId] AS XpoIdentityColumn,
		[Employee_Id],
		[Deduction_Id],
		[TotalAmount],
		[AmortizationAmount],
		[TotalPaid],
		[Balance],
		[NumberOfPayment],
		[StartPaymentDate],
		[DueDate],
		[IsActive],
		[OptimisticLockField],
		[GCRecord]
	FROM [DeductionLedgerHeader]
GO
CREATE PROCEDURE [sp_DeductionLedgerHeader_xpoView_insert]
	@XpoIdentityColumn int OUT,
	@Employee_Id int,
	@Deduction_Id nvarchar(20),
	@TotalAmount money,
	@AmortizationAmount money,
	@TotalPaid money,
	@Balance money,
	@NumberOfPayment int,
	@StartPaymentDate datetime,
	@DueDate datetime,
	@IsActive bit,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [DeductionLedgerHeader](
			[Employee_Id],
			[Deduction_Id],
			[TotalAmount],
			[AmortizationAmount],
			[TotalPaid],
			[Balance],
			[NumberOfPayment],
			[StartPaymentDate],
			[DueDate],
			[IsActive],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@Employee_Id,
			@Deduction_Id,
			@TotalAmount,
			@AmortizationAmount,
			@TotalPaid,
			@Balance,
			@NumberOfPayment,
			@StartPaymentDate,
			@DueDate,
			@IsActive,
			@OptimisticLockField,
			@GCRecord
		);
		SET @XpoIdentityColumn = SCOPE_IDENTITY();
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
CREATE PROCEDURE [sp_DeductionLedgerHeader_xpoView_update]
	@LedgerHeaderId int,
	@old_Employee_Id int,
	@Employee_Id int,
	@old_Deduction_Id nvarchar(20),
	@Deduction_Id nvarchar(20),
	@old_TotalAmount money,
	@TotalAmount money,
	@old_AmortizationAmount money,
	@AmortizationAmount money,
	@old_TotalPaid money,
	@TotalPaid money,
	@old_Balance money,
	@Balance money,
	@old_NumberOfPayment int,
	@NumberOfPayment int,
	@old_StartPaymentDate datetime,
	@StartPaymentDate datetime,
	@old_DueDate datetime,
	@DueDate datetime,
	@old_IsActive bit,
	@IsActive bit,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [DeductionLedgerHeader] SET
		[Employee_Id]=@Employee_Id,
		[Deduction_Id]=@Deduction_Id,
		[TotalAmount]=@TotalAmount,
		[AmortizationAmount]=@AmortizationAmount,
		[TotalPaid]=@TotalPaid,
		[Balance]=@Balance,
		[NumberOfPayment]=@NumberOfPayment,
		[StartPaymentDate]=@StartPaymentDate,
		[DueDate]=@DueDate,
		[IsActive]=@IsActive,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[LedgerHeaderId] = @LedgerHeaderId
GO
CREATE PROCEDURE [sp_DeductionLedgerHeader_xpoView_delete]
	@LedgerHeaderId int,
	@old_Employee_Id int,
	@old_Deduction_Id nvarchar(20),
	@old_TotalAmount money,
	@old_AmortizationAmount money,
	@old_TotalPaid money,
	@old_Balance money,
	@old_NumberOfPayment int,
	@old_StartPaymentDate datetime,
	@old_DueDate datetime,
	@old_IsActive bit,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [DeductionLedgerHeader] WHERE
		[LedgerHeaderId] = @LedgerHeaderId
GO
CREATE TRIGGER [t_DeductionLedgerHeader_xpoView_insert]
ON [DeductionLedgerHeader_xpoView]
INSTEAD OF INSERT AS
BEGIN
	RAISERROR('Use sp_DeductionLedgerHeader_xpoView_insert instead', 16, 1, null);
END
GO
CREATE TRIGGER [t_DeductionLedgerHeader_xpoView_update]
ON [DeductionLedgerHeader_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[XpoIdentityColumn],
			d.[Employee_Id] as [old_Employee_Id],
			i.[Employee_Id],
			d.[Deduction_Id] as [old_Deduction_Id],
			i.[Deduction_Id],
			d.[TotalAmount] as [old_TotalAmount],
			i.[TotalAmount],
			d.[AmortizationAmount] as [old_AmortizationAmount],
			i.[AmortizationAmount],
			d.[TotalPaid] as [old_TotalPaid],
			i.[TotalPaid],
			d.[Balance] as [old_Balance],
			i.[Balance],
			d.[NumberOfPayment] as [old_NumberOfPayment],
			i.[NumberOfPayment],
			d.[StartPaymentDate] as [old_StartPaymentDate],
			i.[StartPaymentDate],
			d.[DueDate] as [old_DueDate],
			i.[DueDate],
			d.[IsActive] as [old_IsActive],
			i.[IsActive],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[XpoIdentityColumn] = d.[XpoIdentityColumn]
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @old_Employee_Id int
	DECLARE @Employee_Id int
	DECLARE @old_Deduction_Id nvarchar(20)
	DECLARE @Deduction_Id nvarchar(20)
	DECLARE @old_TotalAmount money
	DECLARE @TotalAmount money
	DECLARE @old_AmortizationAmount money
	DECLARE @AmortizationAmount money
	DECLARE @old_TotalPaid money
	DECLARE @TotalPaid money
	DECLARE @old_Balance money
	DECLARE @Balance money
	DECLARE @old_NumberOfPayment int
	DECLARE @NumberOfPayment int
	DECLARE @old_StartPaymentDate datetime
	DECLARE @StartPaymentDate datetime
	DECLARE @old_DueDate datetime
	DECLARE @DueDate datetime
	DECLARE @old_IsActive bit
	DECLARE @IsActive bit
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@old_Employee_Id,
		@Employee_Id,
		@old_Deduction_Id,
		@Deduction_Id,
		@old_TotalAmount,
		@TotalAmount,
		@old_AmortizationAmount,
		@AmortizationAmount,
		@old_TotalPaid,
		@TotalPaid,
		@old_Balance,
		@Balance,
		@old_NumberOfPayment,
		@NumberOfPayment,
		@old_StartPaymentDate,
		@StartPaymentDate,
		@old_DueDate,
		@DueDate,
		@old_IsActive,
		@IsActive,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_DeductionLedgerHeader_xpoView_update]
			@XpoIdentityColumn,
			@old_Employee_Id,
			@Employee_Id,
			@old_Deduction_Id,
			@Deduction_Id,
			@old_TotalAmount,
			@TotalAmount,
			@old_AmortizationAmount,
			@AmortizationAmount,
			@old_TotalPaid,
			@TotalPaid,
			@old_Balance,
			@Balance,
			@old_NumberOfPayment,
			@NumberOfPayment,
			@old_StartPaymentDate,
			@StartPaymentDate,
			@old_DueDate,
			@DueDate,
			@old_IsActive,
			@IsActive,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@old_Employee_Id,
			@Employee_Id,
			@old_Deduction_Id,
			@Deduction_Id,
			@old_TotalAmount,
			@TotalAmount,
			@old_AmortizationAmount,
			@AmortizationAmount,
			@old_TotalPaid,
			@TotalPaid,
			@old_Balance,
			@Balance,
			@old_NumberOfPayment,
			@NumberOfPayment,
			@old_StartPaymentDate,
			@StartPaymentDate,
			@old_DueDate,
			@DueDate,
			@old_IsActive,
			@IsActive,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_DeductionLedgerHeader_xpoView_delete]
ON [DeductionLedgerHeader_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[XpoIdentityColumn],
			[Employee_Id],
			[Deduction_Id],
			[TotalAmount],
			[AmortizationAmount],
			[TotalPaid],
			[Balance],
			[NumberOfPayment],
			[StartPaymentDate],
			[DueDate],
			[IsActive],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @Employee_Id int
	DECLARE @Deduction_Id nvarchar(20)
	DECLARE @TotalAmount money
	DECLARE @AmortizationAmount money
	DECLARE @TotalPaid money
	DECLARE @Balance money
	DECLARE @NumberOfPayment int
	DECLARE @StartPaymentDate datetime
	DECLARE @DueDate datetime
	DECLARE @IsActive bit
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@Employee_Id,
		@Deduction_Id,
		@TotalAmount,
		@AmortizationAmount,
		@TotalPaid,
		@Balance,
		@NumberOfPayment,
		@StartPaymentDate,
		@DueDate,
		@IsActive,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_DeductionLedgerHeader_xpoView_delete]
			@XpoIdentityColumn,
			@Employee_Id,
			@Deduction_Id,
			@TotalAmount,
			@AmortizationAmount,
			@TotalPaid,
			@Balance,
			@NumberOfPayment,
			@StartPaymentDate,
			@DueDate,
			@IsActive,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@Employee_Id,
			@Deduction_Id,
			@TotalAmount,
			@AmortizationAmount,
			@TotalPaid,
			@Balance,
			@NumberOfPayment,
			@StartPaymentDate,
			@DueDate,
			@IsActive,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [DeductionSetup_xpoView] AS
	SELECT
		[Record_Id],
		[Deduction_Id],
		[Description],
		[Shortname],
		[SortOrder],
		[ActiveFlag],
		[ResetFlag],
		[OverDraftPriorityNumber],
		[DeductionCategory],
		[AccountId],
		[IsTaxExempted],
		[RptColumn],
		[RptColumnName],
		[IsEditProtected],
		[AccountCode],
		[Is1stHalfDeduction],
		[Is2ndHalfDeduction],
		[IsExpanded],
		[OptimisticLockField],
		[GCRecord]
	FROM [DeductionSetup]
GO
CREATE PROCEDURE [sp_DeductionSetup_xpoView_insert]
	@Record_Id int,
	@Deduction_Id nvarchar(20),
	@Description nvarchar(50),
	@Shortname nvarchar(30),
	@SortOrder smallint,
	@ActiveFlag tinyint,
	@ResetFlag bit,
	@OverDraftPriorityNumber int,
	@DeductionCategory nvarchar(50) = null,
	@AccountId int,
	@IsTaxExempted bit,
	@RptColumn nvarchar(50),
	@RptColumnName nvarchar(10),
	@IsEditProtected bit,
	@AccountCode nvarchar(3),
	@Is1stHalfDeduction bit,
	@Is2ndHalfDeduction bit,
	@IsExpanded bit,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [DeductionSetup](
			[Record_Id],
			[Deduction_Id],
			[Description],
			[Shortname],
			[SortOrder],
			[ActiveFlag],
			[ResetFlag],
			[OverDraftPriorityNumber],
			[DeductionCategory],
			[AccountId],
			[IsTaxExempted],
			[RptColumn],
			[RptColumnName],
			[IsEditProtected],
			[AccountCode],
			[Is1stHalfDeduction],
			[Is2ndHalfDeduction],
			[IsExpanded],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@Record_Id,
			@Deduction_Id,
			@Description,
			@Shortname,
			@SortOrder,
			@ActiveFlag,
			@ResetFlag,
			@OverDraftPriorityNumber,
			@DeductionCategory,
			@AccountId,
			@IsTaxExempted,
			@RptColumn,
			@RptColumnName,
			@IsEditProtected,
			@AccountCode,
			@Is1stHalfDeduction,
			@Is2ndHalfDeduction,
			@IsExpanded,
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
CREATE PROCEDURE [sp_DeductionSetup_xpoView_update]
	@Deduction_Id nvarchar(20),
	@old_Record_Id int,
	@Record_Id int,
	@old_Description nvarchar(50),
	@Description nvarchar(50),
	@old_Shortname nvarchar(30),
	@Shortname nvarchar(30),
	@old_SortOrder smallint,
	@SortOrder smallint,
	@old_ActiveFlag tinyint,
	@ActiveFlag tinyint,
	@old_ResetFlag bit,
	@ResetFlag bit,
	@old_OverDraftPriorityNumber int,
	@OverDraftPriorityNumber int,
	@old_DeductionCategory nvarchar(50),
	@DeductionCategory nvarchar(50),
	@old_AccountId int,
	@AccountId int,
	@old_IsTaxExempted bit,
	@IsTaxExempted bit,
	@old_RptColumn nvarchar(50),
	@RptColumn nvarchar(50),
	@old_RptColumnName nvarchar(10),
	@RptColumnName nvarchar(10),
	@old_IsEditProtected bit,
	@IsEditProtected bit,
	@old_AccountCode nvarchar(3),
	@AccountCode nvarchar(3),
	@old_Is1stHalfDeduction bit,
	@Is1stHalfDeduction bit,
	@old_Is2ndHalfDeduction bit,
	@Is2ndHalfDeduction bit,
	@old_IsExpanded bit,
	@IsExpanded bit,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [DeductionSetup] SET
		[Record_Id]=@Record_Id,
		[Description]=@Description,
		[Shortname]=@Shortname,
		[SortOrder]=@SortOrder,
		[ActiveFlag]=@ActiveFlag,
		[ResetFlag]=@ResetFlag,
		[OverDraftPriorityNumber]=@OverDraftPriorityNumber,
		[DeductionCategory]=@DeductionCategory,
		[AccountId]=@AccountId,
		[IsTaxExempted]=@IsTaxExempted,
		[RptColumn]=@RptColumn,
		[RptColumnName]=@RptColumnName,
		[IsEditProtected]=@IsEditProtected,
		[AccountCode]=@AccountCode,
		[Is1stHalfDeduction]=@Is1stHalfDeduction,
		[Is2ndHalfDeduction]=@Is2ndHalfDeduction,
		[IsExpanded]=@IsExpanded,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[Deduction_Id] = @Deduction_Id
GO
CREATE PROCEDURE [sp_DeductionSetup_xpoView_delete]
	@Deduction_Id nvarchar(20),
	@old_Record_Id int,
	@old_Description nvarchar(50),
	@old_Shortname nvarchar(30),
	@old_SortOrder smallint,
	@old_ActiveFlag tinyint,
	@old_ResetFlag bit,
	@old_OverDraftPriorityNumber int,
	@old_DeductionCategory nvarchar(50),
	@old_AccountId int,
	@old_IsTaxExempted bit,
	@old_RptColumn nvarchar(50),
	@old_RptColumnName nvarchar(10),
	@old_IsEditProtected bit,
	@old_AccountCode nvarchar(3),
	@old_Is1stHalfDeduction bit,
	@old_Is2ndHalfDeduction bit,
	@old_IsExpanded bit,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [DeductionSetup] WHERE
		[Deduction_Id] = @Deduction_Id
GO
CREATE TRIGGER [t_DeductionSetup_xpoView_insert]
ON [DeductionSetup_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[Record_Id],
			[Deduction_Id],
			[Description],
			[Shortname],
			[SortOrder],
			[ActiveFlag],
			[ResetFlag],
			[OverDraftPriorityNumber],
			[DeductionCategory],
			[AccountId],
			[IsTaxExempted],
			[RptColumn],
			[RptColumnName],
			[IsEditProtected],
			[AccountCode],
			[Is1stHalfDeduction],
			[Is2ndHalfDeduction],
			[IsExpanded],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @Record_Id int
	DECLARE @Deduction_Id nvarchar(20)
	DECLARE @Description nvarchar(50)
	DECLARE @Shortname nvarchar(30)
	DECLARE @SortOrder smallint
	DECLARE @ActiveFlag tinyint
	DECLARE @ResetFlag bit
	DECLARE @OverDraftPriorityNumber int
	DECLARE @DeductionCategory nvarchar(50)
	DECLARE @AccountId int
	DECLARE @IsTaxExempted bit
	DECLARE @RptColumn nvarchar(50)
	DECLARE @RptColumnName nvarchar(10)
	DECLARE @IsEditProtected bit
	DECLARE @AccountCode nvarchar(3)
	DECLARE @Is1stHalfDeduction bit
	DECLARE @Is2ndHalfDeduction bit
	DECLARE @IsExpanded bit
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Record_Id,
		@Deduction_Id,
		@Description,
		@Shortname,
		@SortOrder,
		@ActiveFlag,
		@ResetFlag,
		@OverDraftPriorityNumber,
		@DeductionCategory,
		@AccountId,
		@IsTaxExempted,
		@RptColumn,
		@RptColumnName,
		@IsEditProtected,
		@AccountCode,
		@Is1stHalfDeduction,
		@Is2ndHalfDeduction,
		@IsExpanded,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_DeductionSetup_xpoView_insert]
			@Record_Id,
			@Deduction_Id,
			@Description,
			@Shortname,
			@SortOrder,
			@ActiveFlag,
			@ResetFlag,
			@OverDraftPriorityNumber,
			@DeductionCategory,
			@AccountId,
			@IsTaxExempted,
			@RptColumn,
			@RptColumnName,
			@IsEditProtected,
			@AccountCode,
			@Is1stHalfDeduction,
			@Is2ndHalfDeduction,
			@IsExpanded,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Record_Id,
			@Deduction_Id,
			@Description,
			@Shortname,
			@SortOrder,
			@ActiveFlag,
			@ResetFlag,
			@OverDraftPriorityNumber,
			@DeductionCategory,
			@AccountId,
			@IsTaxExempted,
			@RptColumn,
			@RptColumnName,
			@IsEditProtected,
			@AccountCode,
			@Is1stHalfDeduction,
			@Is2ndHalfDeduction,
			@IsExpanded,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_DeductionSetup_xpoView_update]
ON [DeductionSetup_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[Deduction_Id],
			d.[Record_Id] as [old_Record_Id],
			i.[Record_Id],
			d.[Description] as [old_Description],
			i.[Description],
			d.[Shortname] as [old_Shortname],
			i.[Shortname],
			d.[SortOrder] as [old_SortOrder],
			i.[SortOrder],
			d.[ActiveFlag] as [old_ActiveFlag],
			i.[ActiveFlag],
			d.[ResetFlag] as [old_ResetFlag],
			i.[ResetFlag],
			d.[OverDraftPriorityNumber] as [old_OverDraftPriorityNumber],
			i.[OverDraftPriorityNumber],
			d.[DeductionCategory] as [old_DeductionCategory],
			i.[DeductionCategory],
			d.[AccountId] as [old_AccountId],
			i.[AccountId],
			d.[IsTaxExempted] as [old_IsTaxExempted],
			i.[IsTaxExempted],
			d.[RptColumn] as [old_RptColumn],
			i.[RptColumn],
			d.[RptColumnName] as [old_RptColumnName],
			i.[RptColumnName],
			d.[IsEditProtected] as [old_IsEditProtected],
			i.[IsEditProtected],
			d.[AccountCode] as [old_AccountCode],
			i.[AccountCode],
			d.[Is1stHalfDeduction] as [old_Is1stHalfDeduction],
			i.[Is1stHalfDeduction],
			d.[Is2ndHalfDeduction] as [old_Is2ndHalfDeduction],
			i.[Is2ndHalfDeduction],
			d.[IsExpanded] as [old_IsExpanded],
			i.[IsExpanded],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[Deduction_Id] = d.[Deduction_Id]
	OPEN @cur
	DECLARE @Deduction_Id nvarchar(20)
	DECLARE @old_Record_Id int
	DECLARE @Record_Id int
	DECLARE @old_Description nvarchar(50)
	DECLARE @Description nvarchar(50)
	DECLARE @old_Shortname nvarchar(30)
	DECLARE @Shortname nvarchar(30)
	DECLARE @old_SortOrder smallint
	DECLARE @SortOrder smallint
	DECLARE @old_ActiveFlag tinyint
	DECLARE @ActiveFlag tinyint
	DECLARE @old_ResetFlag bit
	DECLARE @ResetFlag bit
	DECLARE @old_OverDraftPriorityNumber int
	DECLARE @OverDraftPriorityNumber int
	DECLARE @old_DeductionCategory nvarchar(50)
	DECLARE @DeductionCategory nvarchar(50)
	DECLARE @old_AccountId int
	DECLARE @AccountId int
	DECLARE @old_IsTaxExempted bit
	DECLARE @IsTaxExempted bit
	DECLARE @old_RptColumn nvarchar(50)
	DECLARE @RptColumn nvarchar(50)
	DECLARE @old_RptColumnName nvarchar(10)
	DECLARE @RptColumnName nvarchar(10)
	DECLARE @old_IsEditProtected bit
	DECLARE @IsEditProtected bit
	DECLARE @old_AccountCode nvarchar(3)
	DECLARE @AccountCode nvarchar(3)
	DECLARE @old_Is1stHalfDeduction bit
	DECLARE @Is1stHalfDeduction bit
	DECLARE @old_Is2ndHalfDeduction bit
	DECLARE @Is2ndHalfDeduction bit
	DECLARE @old_IsExpanded bit
	DECLARE @IsExpanded bit
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Deduction_Id,
		@old_Record_Id,
		@Record_Id,
		@old_Description,
		@Description,
		@old_Shortname,
		@Shortname,
		@old_SortOrder,
		@SortOrder,
		@old_ActiveFlag,
		@ActiveFlag,
		@old_ResetFlag,
		@ResetFlag,
		@old_OverDraftPriorityNumber,
		@OverDraftPriorityNumber,
		@old_DeductionCategory,
		@DeductionCategory,
		@old_AccountId,
		@AccountId,
		@old_IsTaxExempted,
		@IsTaxExempted,
		@old_RptColumn,
		@RptColumn,
		@old_RptColumnName,
		@RptColumnName,
		@old_IsEditProtected,
		@IsEditProtected,
		@old_AccountCode,
		@AccountCode,
		@old_Is1stHalfDeduction,
		@Is1stHalfDeduction,
		@old_Is2ndHalfDeduction,
		@Is2ndHalfDeduction,
		@old_IsExpanded,
		@IsExpanded,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_DeductionSetup_xpoView_update]
			@Deduction_Id,
			@old_Record_Id,
			@Record_Id,
			@old_Description,
			@Description,
			@old_Shortname,
			@Shortname,
			@old_SortOrder,
			@SortOrder,
			@old_ActiveFlag,
			@ActiveFlag,
			@old_ResetFlag,
			@ResetFlag,
			@old_OverDraftPriorityNumber,
			@OverDraftPriorityNumber,
			@old_DeductionCategory,
			@DeductionCategory,
			@old_AccountId,
			@AccountId,
			@old_IsTaxExempted,
			@IsTaxExempted,
			@old_RptColumn,
			@RptColumn,
			@old_RptColumnName,
			@RptColumnName,
			@old_IsEditProtected,
			@IsEditProtected,
			@old_AccountCode,
			@AccountCode,
			@old_Is1stHalfDeduction,
			@Is1stHalfDeduction,
			@old_Is2ndHalfDeduction,
			@Is2ndHalfDeduction,
			@old_IsExpanded,
			@IsExpanded,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Deduction_Id,
			@old_Record_Id,
			@Record_Id,
			@old_Description,
			@Description,
			@old_Shortname,
			@Shortname,
			@old_SortOrder,
			@SortOrder,
			@old_ActiveFlag,
			@ActiveFlag,
			@old_ResetFlag,
			@ResetFlag,
			@old_OverDraftPriorityNumber,
			@OverDraftPriorityNumber,
			@old_DeductionCategory,
			@DeductionCategory,
			@old_AccountId,
			@AccountId,
			@old_IsTaxExempted,
			@IsTaxExempted,
			@old_RptColumn,
			@RptColumn,
			@old_RptColumnName,
			@RptColumnName,
			@old_IsEditProtected,
			@IsEditProtected,
			@old_AccountCode,
			@AccountCode,
			@old_Is1stHalfDeduction,
			@Is1stHalfDeduction,
			@old_Is2ndHalfDeduction,
			@Is2ndHalfDeduction,
			@old_IsExpanded,
			@IsExpanded,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_DeductionSetup_xpoView_delete]
ON [DeductionSetup_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[Record_Id],
			[Deduction_Id],
			[Description],
			[Shortname],
			[SortOrder],
			[ActiveFlag],
			[ResetFlag],
			[OverDraftPriorityNumber],
			[DeductionCategory],
			[AccountId],
			[IsTaxExempted],
			[RptColumn],
			[RptColumnName],
			[IsEditProtected],
			[AccountCode],
			[Is1stHalfDeduction],
			[Is2ndHalfDeduction],
			[IsExpanded],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @Record_Id int
	DECLARE @Deduction_Id nvarchar(20)
	DECLARE @Description nvarchar(50)
	DECLARE @Shortname nvarchar(30)
	DECLARE @SortOrder smallint
	DECLARE @ActiveFlag tinyint
	DECLARE @ResetFlag bit
	DECLARE @OverDraftPriorityNumber int
	DECLARE @DeductionCategory nvarchar(50)
	DECLARE @AccountId int
	DECLARE @IsTaxExempted bit
	DECLARE @RptColumn nvarchar(50)
	DECLARE @RptColumnName nvarchar(10)
	DECLARE @IsEditProtected bit
	DECLARE @AccountCode nvarchar(3)
	DECLARE @Is1stHalfDeduction bit
	DECLARE @Is2ndHalfDeduction bit
	DECLARE @IsExpanded bit
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Record_Id,
		@Deduction_Id,
		@Description,
		@Shortname,
		@SortOrder,
		@ActiveFlag,
		@ResetFlag,
		@OverDraftPriorityNumber,
		@DeductionCategory,
		@AccountId,
		@IsTaxExempted,
		@RptColumn,
		@RptColumnName,
		@IsEditProtected,
		@AccountCode,
		@Is1stHalfDeduction,
		@Is2ndHalfDeduction,
		@IsExpanded,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_DeductionSetup_xpoView_delete]
			@Deduction_Id,
			@Record_Id,
			@Description,
			@Shortname,
			@SortOrder,
			@ActiveFlag,
			@ResetFlag,
			@OverDraftPriorityNumber,
			@DeductionCategory,
			@AccountId,
			@IsTaxExempted,
			@RptColumn,
			@RptColumnName,
			@IsEditProtected,
			@AccountCode,
			@Is1stHalfDeduction,
			@Is2ndHalfDeduction,
			@IsExpanded,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Record_Id,
			@Deduction_Id,
			@Description,
			@Shortname,
			@SortOrder,
			@ActiveFlag,
			@ResetFlag,
			@OverDraftPriorityNumber,
			@DeductionCategory,
			@AccountId,
			@IsTaxExempted,
			@RptColumn,
			@RptColumnName,
			@IsEditProtected,
			@AccountCode,
			@Is1stHalfDeduction,
			@Is2ndHalfDeduction,
			@IsExpanded,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [Employee_xpoView] AS
	SELECT
		[Record_Id],
		[Employee_Id],
		[PersonnelId],
		[EmployeeName],
		[LastName],
		[FirstName],
		[MiddleName],
		[Suffix],
		[BirthDate],
		[DateHired],
		[DatePermanent],
		[DateSeparated],
		[JobPositionCode],
		[EmploymentStatus],
		[SSSNo],
		[GSISNo],
		[HDMFNo],
		[PHICNo],
		[TIN],
		[CompanyId],
		[DepartmentId],
		[DivisionId],
		[SectionId],
		[BankCode],
		[GroupNumber],
		[HasPayroll],
		[HasPHIC],
		[HasBIR],
		[HasHDMF],
		[HasSSS],
		[OfficeCode],
		[DivisionCode],
		[Salary],
		[PayType],
		[BankAcctNumber],
		[TaxExemptionCode],
		[IsActive],
		[hasPagIBIG2],
		[hasPagIBIG1],
		[hasGSIS],
		[hasACA],
		[hasPERA],
		[hasCoop],
		[Union_Member],
		[BatchCode],
		[NetPayLimit],
		[SalaryGrade_ID],
		[StepIncrement],
		[Photo],
		[EmploymentDate],
		[GSISNumber],
		[SSSNumber],
		[PHICNumber],
		[HDMFNumber],
		[DepartmentCode],
		[Give13thMonth],
		[BranchId],
		[ContactInfoId],
		[IsLWOPDeductSalary],
		[PhotoURL],
		[OptimisticLockField],
		[GCRecord]
	FROM [Employee]
GO
CREATE PROCEDURE [sp_Employee_xpoView_insert]
	@Record_Id int,
	@Employee_Id int,
	@PersonnelId int,
	@EmployeeName nvarchar(128),
	@LastName nvarchar(100),
	@FirstName nvarchar(100),
	@MiddleName nvarchar(100),
	@Suffix nvarchar(50),
	@BirthDate datetime,
	@DateHired datetime,
	@DatePermanent datetime,
	@DateSeparated datetime,
	@JobPositionCode int,
	@EmploymentStatus nvarchar(15),
	@SSSNo nvarchar(15),
	@GSISNo nvarchar(15),
	@HDMFNo nvarchar(15),
	@PHICNo nvarchar(15),
	@TIN nvarchar(15),
	@CompanyId int,
	@DepartmentId int,
	@DivisionId int,
	@SectionId int,
	@BankCode nvarchar(15),
	@GroupNumber nvarchar(1),
	@HasPayroll bit,
	@HasPHIC bit,
	@HasBIR bit,
	@HasHDMF bit,
	@HasSSS bit,
	@OfficeCode nvarchar(10),
	@DivisionCode nvarchar(25),
	@Salary money,
	@PayType nvarchar(15),
	@BankAcctNumber nvarchar(15),
	@TaxExemptionCode nvarchar(15),
	@IsActive bit,
	@hasPagIBIG2 bit,
	@hasPagIBIG1 bit,
	@hasGSIS bit,
	@hasACA bit,
	@hasPERA bit,
	@hasCoop bit,
	@Union_Member bit,
	@BatchCode nvarchar(3),
	@NetPayLimit money,
	@SalaryGrade_ID int,
	@StepIncrement smallint,
	@Photo varbinary(max),
	@EmploymentDate datetime,
	@GSISNumber nvarchar(15),
	@SSSNumber nvarchar(15),
	@PHICNumber nvarchar(15),
	@HDMFNumber nvarchar(15),
	@DepartmentCode nvarchar(25),
	@Give13thMonth bit,
	@BranchId int,
	@ContactInfoId int,
	@IsLWOPDeductSalary bit,
	@PhotoURL nvarchar(100),
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [Employee](
			[Record_Id],
			[Employee_Id],
			[PersonnelId],
			[EmployeeName],
			[LastName],
			[FirstName],
			[MiddleName],
			[Suffix],
			[BirthDate],
			[DateHired],
			[DatePermanent],
			[DateSeparated],
			[JobPositionCode],
			[EmploymentStatus],
			[SSSNo],
			[GSISNo],
			[HDMFNo],
			[PHICNo],
			[TIN],
			[CompanyId],
			[DepartmentId],
			[DivisionId],
			[SectionId],
			[BankCode],
			[GroupNumber],
			[HasPayroll],
			[HasPHIC],
			[HasBIR],
			[HasHDMF],
			[HasSSS],
			[OfficeCode],
			[DivisionCode],
			[Salary],
			[PayType],
			[BankAcctNumber],
			[TaxExemptionCode],
			[IsActive],
			[hasPagIBIG2],
			[hasPagIBIG1],
			[hasGSIS],
			[hasACA],
			[hasPERA],
			[hasCoop],
			[Union_Member],
			[BatchCode],
			[NetPayLimit],
			[SalaryGrade_ID],
			[StepIncrement],
			[Photo],
			[EmploymentDate],
			[GSISNumber],
			[SSSNumber],
			[PHICNumber],
			[HDMFNumber],
			[DepartmentCode],
			[Give13thMonth],
			[BranchId],
			[ContactInfoId],
			[IsLWOPDeductSalary],
			[PhotoURL],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@Record_Id,
			@Employee_Id,
			@PersonnelId,
			@EmployeeName,
			@LastName,
			@FirstName,
			@MiddleName,
			@Suffix,
			@BirthDate,
			@DateHired,
			@DatePermanent,
			@DateSeparated,
			@JobPositionCode,
			@EmploymentStatus,
			@SSSNo,
			@GSISNo,
			@HDMFNo,
			@PHICNo,
			@TIN,
			@CompanyId,
			@DepartmentId,
			@DivisionId,
			@SectionId,
			@BankCode,
			@GroupNumber,
			@HasPayroll,
			@HasPHIC,
			@HasBIR,
			@HasHDMF,
			@HasSSS,
			@OfficeCode,
			@DivisionCode,
			@Salary,
			@PayType,
			@BankAcctNumber,
			@TaxExemptionCode,
			@IsActive,
			@hasPagIBIG2,
			@hasPagIBIG1,
			@hasGSIS,
			@hasACA,
			@hasPERA,
			@hasCoop,
			@Union_Member,
			@BatchCode,
			@NetPayLimit,
			@SalaryGrade_ID,
			@StepIncrement,
			@Photo,
			@EmploymentDate,
			@GSISNumber,
			@SSSNumber,
			@PHICNumber,
			@HDMFNumber,
			@DepartmentCode,
			@Give13thMonth,
			@BranchId,
			@ContactInfoId,
			@IsLWOPDeductSalary,
			@PhotoURL,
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
	@Employee_Id int,
	@old_Record_Id int,
	@Record_Id int,
	@old_PersonnelId int,
	@PersonnelId int,
	@old_EmployeeName nvarchar(128),
	@EmployeeName nvarchar(128),
	@old_LastName nvarchar(100),
	@LastName nvarchar(100),
	@old_FirstName nvarchar(100),
	@FirstName nvarchar(100),
	@old_MiddleName nvarchar(100),
	@MiddleName nvarchar(100),
	@old_Suffix nvarchar(50),
	@Suffix nvarchar(50),
	@old_BirthDate datetime,
	@BirthDate datetime,
	@old_DateHired datetime,
	@DateHired datetime,
	@old_DatePermanent datetime,
	@DatePermanent datetime,
	@old_DateSeparated datetime,
	@DateSeparated datetime,
	@old_JobPositionCode int,
	@JobPositionCode int,
	@old_EmploymentStatus nvarchar(15),
	@EmploymentStatus nvarchar(15),
	@old_SSSNo nvarchar(15),
	@SSSNo nvarchar(15),
	@old_GSISNo nvarchar(15),
	@GSISNo nvarchar(15),
	@old_HDMFNo nvarchar(15),
	@HDMFNo nvarchar(15),
	@old_PHICNo nvarchar(15),
	@PHICNo nvarchar(15),
	@old_TIN nvarchar(15),
	@TIN nvarchar(15),
	@old_CompanyId int,
	@CompanyId int,
	@old_DepartmentId int,
	@DepartmentId int,
	@old_DivisionId int,
	@DivisionId int,
	@old_SectionId int,
	@SectionId int,
	@old_BankCode nvarchar(15),
	@BankCode nvarchar(15),
	@old_GroupNumber nvarchar(1),
	@GroupNumber nvarchar(1),
	@old_HasPayroll bit,
	@HasPayroll bit,
	@old_HasPHIC bit,
	@HasPHIC bit,
	@old_HasBIR bit,
	@HasBIR bit,
	@old_HasHDMF bit,
	@HasHDMF bit,
	@old_HasSSS bit,
	@HasSSS bit,
	@old_OfficeCode nvarchar(10),
	@OfficeCode nvarchar(10),
	@old_DivisionCode nvarchar(25),
	@DivisionCode nvarchar(25),
	@old_Salary money,
	@Salary money,
	@old_PayType nvarchar(15),
	@PayType nvarchar(15),
	@old_BankAcctNumber nvarchar(15),
	@BankAcctNumber nvarchar(15),
	@old_TaxExemptionCode nvarchar(15),
	@TaxExemptionCode nvarchar(15),
	@old_IsActive bit,
	@IsActive bit,
	@old_hasPagIBIG2 bit,
	@hasPagIBIG2 bit,
	@old_hasPagIBIG1 bit,
	@hasPagIBIG1 bit,
	@old_hasGSIS bit,
	@hasGSIS bit,
	@old_hasACA bit,
	@hasACA bit,
	@old_hasPERA bit,
	@hasPERA bit,
	@old_hasCoop bit,
	@hasCoop bit,
	@old_Union_Member bit,
	@Union_Member bit,
	@old_BatchCode nvarchar(3),
	@BatchCode nvarchar(3),
	@old_NetPayLimit money,
	@NetPayLimit money,
	@old_SalaryGrade_ID int,
	@SalaryGrade_ID int,
	@old_StepIncrement smallint,
	@StepIncrement smallint,
	@old_Photo varbinary(max),
	@Photo varbinary(max),
	@old_EmploymentDate datetime,
	@EmploymentDate datetime,
	@old_GSISNumber nvarchar(15),
	@GSISNumber nvarchar(15),
	@old_SSSNumber nvarchar(15),
	@SSSNumber nvarchar(15),
	@old_PHICNumber nvarchar(15),
	@PHICNumber nvarchar(15),
	@old_HDMFNumber nvarchar(15),
	@HDMFNumber nvarchar(15),
	@old_DepartmentCode nvarchar(25),
	@DepartmentCode nvarchar(25),
	@old_Give13thMonth bit,
	@Give13thMonth bit,
	@old_BranchId int,
	@BranchId int,
	@old_ContactInfoId int,
	@ContactInfoId int,
	@old_IsLWOPDeductSalary bit,
	@IsLWOPDeductSalary bit,
	@old_PhotoURL nvarchar(100),
	@PhotoURL nvarchar(100),
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [Employee] SET
		[Record_Id]=@Record_Id,
		[PersonnelId]=@PersonnelId,
		[EmployeeName]=@EmployeeName,
		[LastName]=@LastName,
		[FirstName]=@FirstName,
		[MiddleName]=@MiddleName,
		[Suffix]=@Suffix,
		[BirthDate]=@BirthDate,
		[DateHired]=@DateHired,
		[DatePermanent]=@DatePermanent,
		[DateSeparated]=@DateSeparated,
		[JobPositionCode]=@JobPositionCode,
		[EmploymentStatus]=@EmploymentStatus,
		[SSSNo]=@SSSNo,
		[GSISNo]=@GSISNo,
		[HDMFNo]=@HDMFNo,
		[PHICNo]=@PHICNo,
		[TIN]=@TIN,
		[CompanyId]=@CompanyId,
		[DepartmentId]=@DepartmentId,
		[DivisionId]=@DivisionId,
		[SectionId]=@SectionId,
		[BankCode]=@BankCode,
		[GroupNumber]=@GroupNumber,
		[HasPayroll]=@HasPayroll,
		[HasPHIC]=@HasPHIC,
		[HasBIR]=@HasBIR,
		[HasHDMF]=@HasHDMF,
		[HasSSS]=@HasSSS,
		[OfficeCode]=@OfficeCode,
		[DivisionCode]=@DivisionCode,
		[Salary]=@Salary,
		[PayType]=@PayType,
		[BankAcctNumber]=@BankAcctNumber,
		[TaxExemptionCode]=@TaxExemptionCode,
		[IsActive]=@IsActive,
		[hasPagIBIG2]=@hasPagIBIG2,
		[hasPagIBIG1]=@hasPagIBIG1,
		[hasGSIS]=@hasGSIS,
		[hasACA]=@hasACA,
		[hasPERA]=@hasPERA,
		[hasCoop]=@hasCoop,
		[Union_Member]=@Union_Member,
		[BatchCode]=@BatchCode,
		[NetPayLimit]=@NetPayLimit,
		[SalaryGrade_ID]=@SalaryGrade_ID,
		[StepIncrement]=@StepIncrement,
		[Photo]=@Photo,
		[EmploymentDate]=@EmploymentDate,
		[GSISNumber]=@GSISNumber,
		[SSSNumber]=@SSSNumber,
		[PHICNumber]=@PHICNumber,
		[HDMFNumber]=@HDMFNumber,
		[DepartmentCode]=@DepartmentCode,
		[Give13thMonth]=@Give13thMonth,
		[BranchId]=@BranchId,
		[ContactInfoId]=@ContactInfoId,
		[IsLWOPDeductSalary]=@IsLWOPDeductSalary,
		[PhotoURL]=@PhotoURL,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[Employee_Id] = @Employee_Id
GO
CREATE PROCEDURE [sp_Employee_xpoView_delete]
	@Employee_Id int,
	@old_Record_Id int,
	@old_PersonnelId int,
	@old_EmployeeName nvarchar(128),
	@old_LastName nvarchar(100),
	@old_FirstName nvarchar(100),
	@old_MiddleName nvarchar(100),
	@old_Suffix nvarchar(50),
	@old_BirthDate datetime,
	@old_DateHired datetime,
	@old_DatePermanent datetime,
	@old_DateSeparated datetime,
	@old_JobPositionCode int,
	@old_EmploymentStatus nvarchar(15),
	@old_SSSNo nvarchar(15),
	@old_GSISNo nvarchar(15),
	@old_HDMFNo nvarchar(15),
	@old_PHICNo nvarchar(15),
	@old_TIN nvarchar(15),
	@old_CompanyId int,
	@old_DepartmentId int,
	@old_DivisionId int,
	@old_SectionId int,
	@old_BankCode nvarchar(15),
	@old_GroupNumber nvarchar(1),
	@old_HasPayroll bit,
	@old_HasPHIC bit,
	@old_HasBIR bit,
	@old_HasHDMF bit,
	@old_HasSSS bit,
	@old_OfficeCode nvarchar(10),
	@old_DivisionCode nvarchar(25),
	@old_Salary money,
	@old_PayType nvarchar(15),
	@old_BankAcctNumber nvarchar(15),
	@old_TaxExemptionCode nvarchar(15),
	@old_IsActive bit,
	@old_hasPagIBIG2 bit,
	@old_hasPagIBIG1 bit,
	@old_hasGSIS bit,
	@old_hasACA bit,
	@old_hasPERA bit,
	@old_hasCoop bit,
	@old_Union_Member bit,
	@old_BatchCode nvarchar(3),
	@old_NetPayLimit money,
	@old_SalaryGrade_ID int,
	@old_StepIncrement smallint,
	@old_Photo varbinary(max),
	@old_EmploymentDate datetime,
	@old_GSISNumber nvarchar(15),
	@old_SSSNumber nvarchar(15),
	@old_PHICNumber nvarchar(15),
	@old_HDMFNumber nvarchar(15),
	@old_DepartmentCode nvarchar(25),
	@old_Give13thMonth bit,
	@old_BranchId int,
	@old_ContactInfoId int,
	@old_IsLWOPDeductSalary bit,
	@old_PhotoURL nvarchar(100),
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [Employee] WHERE
		[Employee_Id] = @Employee_Id
GO
CREATE TRIGGER [t_Employee_xpoView_insert]
ON [Employee_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[Record_Id],
			[Employee_Id],
			[PersonnelId],
			[EmployeeName],
			[LastName],
			[FirstName],
			[MiddleName],
			[Suffix],
			[BirthDate],
			[DateHired],
			[DatePermanent],
			[DateSeparated],
			[JobPositionCode],
			[EmploymentStatus],
			[SSSNo],
			[GSISNo],
			[HDMFNo],
			[PHICNo],
			[TIN],
			[CompanyId],
			[DepartmentId],
			[DivisionId],
			[SectionId],
			[BankCode],
			[GroupNumber],
			[HasPayroll],
			[HasPHIC],
			[HasBIR],
			[HasHDMF],
			[HasSSS],
			[OfficeCode],
			[DivisionCode],
			[Salary],
			[PayType],
			[BankAcctNumber],
			[TaxExemptionCode],
			[IsActive],
			[hasPagIBIG2],
			[hasPagIBIG1],
			[hasGSIS],
			[hasACA],
			[hasPERA],
			[hasCoop],
			[Union_Member],
			[BatchCode],
			[NetPayLimit],
			[SalaryGrade_ID],
			[StepIncrement],
			[Photo],
			[EmploymentDate],
			[GSISNumber],
			[SSSNumber],
			[PHICNumber],
			[HDMFNumber],
			[DepartmentCode],
			[Give13thMonth],
			[BranchId],
			[ContactInfoId],
			[IsLWOPDeductSalary],
			[PhotoURL],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @Record_Id int
	DECLARE @Employee_Id int
	DECLARE @PersonnelId int
	DECLARE @EmployeeName nvarchar(128)
	DECLARE @LastName nvarchar(100)
	DECLARE @FirstName nvarchar(100)
	DECLARE @MiddleName nvarchar(100)
	DECLARE @Suffix nvarchar(50)
	DECLARE @BirthDate datetime
	DECLARE @DateHired datetime
	DECLARE @DatePermanent datetime
	DECLARE @DateSeparated datetime
	DECLARE @JobPositionCode int
	DECLARE @EmploymentStatus nvarchar(15)
	DECLARE @SSSNo nvarchar(15)
	DECLARE @GSISNo nvarchar(15)
	DECLARE @HDMFNo nvarchar(15)
	DECLARE @PHICNo nvarchar(15)
	DECLARE @TIN nvarchar(15)
	DECLARE @CompanyId int
	DECLARE @DepartmentId int
	DECLARE @DivisionId int
	DECLARE @SectionId int
	DECLARE @BankCode nvarchar(15)
	DECLARE @GroupNumber nvarchar(1)
	DECLARE @HasPayroll bit
	DECLARE @HasPHIC bit
	DECLARE @HasBIR bit
	DECLARE @HasHDMF bit
	DECLARE @HasSSS bit
	DECLARE @OfficeCode nvarchar(10)
	DECLARE @DivisionCode nvarchar(25)
	DECLARE @Salary money
	DECLARE @PayType nvarchar(15)
	DECLARE @BankAcctNumber nvarchar(15)
	DECLARE @TaxExemptionCode nvarchar(15)
	DECLARE @IsActive bit
	DECLARE @hasPagIBIG2 bit
	DECLARE @hasPagIBIG1 bit
	DECLARE @hasGSIS bit
	DECLARE @hasACA bit
	DECLARE @hasPERA bit
	DECLARE @hasCoop bit
	DECLARE @Union_Member bit
	DECLARE @BatchCode nvarchar(3)
	DECLARE @NetPayLimit money
	DECLARE @SalaryGrade_ID int
	DECLARE @StepIncrement smallint
	DECLARE @Photo varbinary(max)
	DECLARE @EmploymentDate datetime
	DECLARE @GSISNumber nvarchar(15)
	DECLARE @SSSNumber nvarchar(15)
	DECLARE @PHICNumber nvarchar(15)
	DECLARE @HDMFNumber nvarchar(15)
	DECLARE @DepartmentCode nvarchar(25)
	DECLARE @Give13thMonth bit
	DECLARE @BranchId int
	DECLARE @ContactInfoId int
	DECLARE @IsLWOPDeductSalary bit
	DECLARE @PhotoURL nvarchar(100)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Record_Id,
		@Employee_Id,
		@PersonnelId,
		@EmployeeName,
		@LastName,
		@FirstName,
		@MiddleName,
		@Suffix,
		@BirthDate,
		@DateHired,
		@DatePermanent,
		@DateSeparated,
		@JobPositionCode,
		@EmploymentStatus,
		@SSSNo,
		@GSISNo,
		@HDMFNo,
		@PHICNo,
		@TIN,
		@CompanyId,
		@DepartmentId,
		@DivisionId,
		@SectionId,
		@BankCode,
		@GroupNumber,
		@HasPayroll,
		@HasPHIC,
		@HasBIR,
		@HasHDMF,
		@HasSSS,
		@OfficeCode,
		@DivisionCode,
		@Salary,
		@PayType,
		@BankAcctNumber,
		@TaxExemptionCode,
		@IsActive,
		@hasPagIBIG2,
		@hasPagIBIG1,
		@hasGSIS,
		@hasACA,
		@hasPERA,
		@hasCoop,
		@Union_Member,
		@BatchCode,
		@NetPayLimit,
		@SalaryGrade_ID,
		@StepIncrement,
		@Photo,
		@EmploymentDate,
		@GSISNumber,
		@SSSNumber,
		@PHICNumber,
		@HDMFNumber,
		@DepartmentCode,
		@Give13thMonth,
		@BranchId,
		@ContactInfoId,
		@IsLWOPDeductSalary,
		@PhotoURL,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Employee_xpoView_insert]
			@Record_Id,
			@Employee_Id,
			@PersonnelId,
			@EmployeeName,
			@LastName,
			@FirstName,
			@MiddleName,
			@Suffix,
			@BirthDate,
			@DateHired,
			@DatePermanent,
			@DateSeparated,
			@JobPositionCode,
			@EmploymentStatus,
			@SSSNo,
			@GSISNo,
			@HDMFNo,
			@PHICNo,
			@TIN,
			@CompanyId,
			@DepartmentId,
			@DivisionId,
			@SectionId,
			@BankCode,
			@GroupNumber,
			@HasPayroll,
			@HasPHIC,
			@HasBIR,
			@HasHDMF,
			@HasSSS,
			@OfficeCode,
			@DivisionCode,
			@Salary,
			@PayType,
			@BankAcctNumber,
			@TaxExemptionCode,
			@IsActive,
			@hasPagIBIG2,
			@hasPagIBIG1,
			@hasGSIS,
			@hasACA,
			@hasPERA,
			@hasCoop,
			@Union_Member,
			@BatchCode,
			@NetPayLimit,
			@SalaryGrade_ID,
			@StepIncrement,
			@Photo,
			@EmploymentDate,
			@GSISNumber,
			@SSSNumber,
			@PHICNumber,
			@HDMFNumber,
			@DepartmentCode,
			@Give13thMonth,
			@BranchId,
			@ContactInfoId,
			@IsLWOPDeductSalary,
			@PhotoURL,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Record_Id,
			@Employee_Id,
			@PersonnelId,
			@EmployeeName,
			@LastName,
			@FirstName,
			@MiddleName,
			@Suffix,
			@BirthDate,
			@DateHired,
			@DatePermanent,
			@DateSeparated,
			@JobPositionCode,
			@EmploymentStatus,
			@SSSNo,
			@GSISNo,
			@HDMFNo,
			@PHICNo,
			@TIN,
			@CompanyId,
			@DepartmentId,
			@DivisionId,
			@SectionId,
			@BankCode,
			@GroupNumber,
			@HasPayroll,
			@HasPHIC,
			@HasBIR,
			@HasHDMF,
			@HasSSS,
			@OfficeCode,
			@DivisionCode,
			@Salary,
			@PayType,
			@BankAcctNumber,
			@TaxExemptionCode,
			@IsActive,
			@hasPagIBIG2,
			@hasPagIBIG1,
			@hasGSIS,
			@hasACA,
			@hasPERA,
			@hasCoop,
			@Union_Member,
			@BatchCode,
			@NetPayLimit,
			@SalaryGrade_ID,
			@StepIncrement,
			@Photo,
			@EmploymentDate,
			@GSISNumber,
			@SSSNumber,
			@PHICNumber,
			@HDMFNumber,
			@DepartmentCode,
			@Give13thMonth,
			@BranchId,
			@ContactInfoId,
			@IsLWOPDeductSalary,
			@PhotoURL,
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
			i.[Employee_Id],
			d.[Record_Id] as [old_Record_Id],
			i.[Record_Id],
			d.[PersonnelId] as [old_PersonnelId],
			i.[PersonnelId],
			d.[EmployeeName] as [old_EmployeeName],
			i.[EmployeeName],
			d.[LastName] as [old_LastName],
			i.[LastName],
			d.[FirstName] as [old_FirstName],
			i.[FirstName],
			d.[MiddleName] as [old_MiddleName],
			i.[MiddleName],
			d.[Suffix] as [old_Suffix],
			i.[Suffix],
			d.[BirthDate] as [old_BirthDate],
			i.[BirthDate],
			d.[DateHired] as [old_DateHired],
			i.[DateHired],
			d.[DatePermanent] as [old_DatePermanent],
			i.[DatePermanent],
			d.[DateSeparated] as [old_DateSeparated],
			i.[DateSeparated],
			d.[JobPositionCode] as [old_JobPositionCode],
			i.[JobPositionCode],
			d.[EmploymentStatus] as [old_EmploymentStatus],
			i.[EmploymentStatus],
			d.[SSSNo] as [old_SSSNo],
			i.[SSSNo],
			d.[GSISNo] as [old_GSISNo],
			i.[GSISNo],
			d.[HDMFNo] as [old_HDMFNo],
			i.[HDMFNo],
			d.[PHICNo] as [old_PHICNo],
			i.[PHICNo],
			d.[TIN] as [old_TIN],
			i.[TIN],
			d.[CompanyId] as [old_CompanyId],
			i.[CompanyId],
			d.[DepartmentId] as [old_DepartmentId],
			i.[DepartmentId],
			d.[DivisionId] as [old_DivisionId],
			i.[DivisionId],
			d.[SectionId] as [old_SectionId],
			i.[SectionId],
			d.[BankCode] as [old_BankCode],
			i.[BankCode],
			d.[GroupNumber] as [old_GroupNumber],
			i.[GroupNumber],
			d.[HasPayroll] as [old_HasPayroll],
			i.[HasPayroll],
			d.[HasPHIC] as [old_HasPHIC],
			i.[HasPHIC],
			d.[HasBIR] as [old_HasBIR],
			i.[HasBIR],
			d.[HasHDMF] as [old_HasHDMF],
			i.[HasHDMF],
			d.[HasSSS] as [old_HasSSS],
			i.[HasSSS],
			d.[OfficeCode] as [old_OfficeCode],
			i.[OfficeCode],
			d.[DivisionCode] as [old_DivisionCode],
			i.[DivisionCode],
			d.[Salary] as [old_Salary],
			i.[Salary],
			d.[PayType] as [old_PayType],
			i.[PayType],
			d.[BankAcctNumber] as [old_BankAcctNumber],
			i.[BankAcctNumber],
			d.[TaxExemptionCode] as [old_TaxExemptionCode],
			i.[TaxExemptionCode],
			d.[IsActive] as [old_IsActive],
			i.[IsActive],
			d.[hasPagIBIG2] as [old_hasPagIBIG2],
			i.[hasPagIBIG2],
			d.[hasPagIBIG1] as [old_hasPagIBIG1],
			i.[hasPagIBIG1],
			d.[hasGSIS] as [old_hasGSIS],
			i.[hasGSIS],
			d.[hasACA] as [old_hasACA],
			i.[hasACA],
			d.[hasPERA] as [old_hasPERA],
			i.[hasPERA],
			d.[hasCoop] as [old_hasCoop],
			i.[hasCoop],
			d.[Union_Member] as [old_Union_Member],
			i.[Union_Member],
			d.[BatchCode] as [old_BatchCode],
			i.[BatchCode],
			d.[NetPayLimit] as [old_NetPayLimit],
			i.[NetPayLimit],
			d.[SalaryGrade_ID] as [old_SalaryGrade_ID],
			i.[SalaryGrade_ID],
			d.[StepIncrement] as [old_StepIncrement],
			i.[StepIncrement],
			d.[Photo] as [old_Photo],
			i.[Photo],
			d.[EmploymentDate] as [old_EmploymentDate],
			i.[EmploymentDate],
			d.[GSISNumber] as [old_GSISNumber],
			i.[GSISNumber],
			d.[SSSNumber] as [old_SSSNumber],
			i.[SSSNumber],
			d.[PHICNumber] as [old_PHICNumber],
			i.[PHICNumber],
			d.[HDMFNumber] as [old_HDMFNumber],
			i.[HDMFNumber],
			d.[DepartmentCode] as [old_DepartmentCode],
			i.[DepartmentCode],
			d.[Give13thMonth] as [old_Give13thMonth],
			i.[Give13thMonth],
			d.[BranchId] as [old_BranchId],
			i.[BranchId],
			d.[ContactInfoId] as [old_ContactInfoId],
			i.[ContactInfoId],
			d.[IsLWOPDeductSalary] as [old_IsLWOPDeductSalary],
			i.[IsLWOPDeductSalary],
			d.[PhotoURL] as [old_PhotoURL],
			i.[PhotoURL],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[Employee_Id] = d.[Employee_Id]
	OPEN @cur
	DECLARE @Employee_Id int
	DECLARE @old_Record_Id int
	DECLARE @Record_Id int
	DECLARE @old_PersonnelId int
	DECLARE @PersonnelId int
	DECLARE @old_EmployeeName nvarchar(128)
	DECLARE @EmployeeName nvarchar(128)
	DECLARE @old_LastName nvarchar(100)
	DECLARE @LastName nvarchar(100)
	DECLARE @old_FirstName nvarchar(100)
	DECLARE @FirstName nvarchar(100)
	DECLARE @old_MiddleName nvarchar(100)
	DECLARE @MiddleName nvarchar(100)
	DECLARE @old_Suffix nvarchar(50)
	DECLARE @Suffix nvarchar(50)
	DECLARE @old_BirthDate datetime
	DECLARE @BirthDate datetime
	DECLARE @old_DateHired datetime
	DECLARE @DateHired datetime
	DECLARE @old_DatePermanent datetime
	DECLARE @DatePermanent datetime
	DECLARE @old_DateSeparated datetime
	DECLARE @DateSeparated datetime
	DECLARE @old_JobPositionCode int
	DECLARE @JobPositionCode int
	DECLARE @old_EmploymentStatus nvarchar(15)
	DECLARE @EmploymentStatus nvarchar(15)
	DECLARE @old_SSSNo nvarchar(15)
	DECLARE @SSSNo nvarchar(15)
	DECLARE @old_GSISNo nvarchar(15)
	DECLARE @GSISNo nvarchar(15)
	DECLARE @old_HDMFNo nvarchar(15)
	DECLARE @HDMFNo nvarchar(15)
	DECLARE @old_PHICNo nvarchar(15)
	DECLARE @PHICNo nvarchar(15)
	DECLARE @old_TIN nvarchar(15)
	DECLARE @TIN nvarchar(15)
	DECLARE @old_CompanyId int
	DECLARE @CompanyId int
	DECLARE @old_DepartmentId int
	DECLARE @DepartmentId int
	DECLARE @old_DivisionId int
	DECLARE @DivisionId int
	DECLARE @old_SectionId int
	DECLARE @SectionId int
	DECLARE @old_BankCode nvarchar(15)
	DECLARE @BankCode nvarchar(15)
	DECLARE @old_GroupNumber nvarchar(1)
	DECLARE @GroupNumber nvarchar(1)
	DECLARE @old_HasPayroll bit
	DECLARE @HasPayroll bit
	DECLARE @old_HasPHIC bit
	DECLARE @HasPHIC bit
	DECLARE @old_HasBIR bit
	DECLARE @HasBIR bit
	DECLARE @old_HasHDMF bit
	DECLARE @HasHDMF bit
	DECLARE @old_HasSSS bit
	DECLARE @HasSSS bit
	DECLARE @old_OfficeCode nvarchar(10)
	DECLARE @OfficeCode nvarchar(10)
	DECLARE @old_DivisionCode nvarchar(25)
	DECLARE @DivisionCode nvarchar(25)
	DECLARE @old_Salary money
	DECLARE @Salary money
	DECLARE @old_PayType nvarchar(15)
	DECLARE @PayType nvarchar(15)
	DECLARE @old_BankAcctNumber nvarchar(15)
	DECLARE @BankAcctNumber nvarchar(15)
	DECLARE @old_TaxExemptionCode nvarchar(15)
	DECLARE @TaxExemptionCode nvarchar(15)
	DECLARE @old_IsActive bit
	DECLARE @IsActive bit
	DECLARE @old_hasPagIBIG2 bit
	DECLARE @hasPagIBIG2 bit
	DECLARE @old_hasPagIBIG1 bit
	DECLARE @hasPagIBIG1 bit
	DECLARE @old_hasGSIS bit
	DECLARE @hasGSIS bit
	DECLARE @old_hasACA bit
	DECLARE @hasACA bit
	DECLARE @old_hasPERA bit
	DECLARE @hasPERA bit
	DECLARE @old_hasCoop bit
	DECLARE @hasCoop bit
	DECLARE @old_Union_Member bit
	DECLARE @Union_Member bit
	DECLARE @old_BatchCode nvarchar(3)
	DECLARE @BatchCode nvarchar(3)
	DECLARE @old_NetPayLimit money
	DECLARE @NetPayLimit money
	DECLARE @old_SalaryGrade_ID int
	DECLARE @SalaryGrade_ID int
	DECLARE @old_StepIncrement smallint
	DECLARE @StepIncrement smallint
	DECLARE @old_Photo varbinary(max)
	DECLARE @Photo varbinary(max)
	DECLARE @old_EmploymentDate datetime
	DECLARE @EmploymentDate datetime
	DECLARE @old_GSISNumber nvarchar(15)
	DECLARE @GSISNumber nvarchar(15)
	DECLARE @old_SSSNumber nvarchar(15)
	DECLARE @SSSNumber nvarchar(15)
	DECLARE @old_PHICNumber nvarchar(15)
	DECLARE @PHICNumber nvarchar(15)
	DECLARE @old_HDMFNumber nvarchar(15)
	DECLARE @HDMFNumber nvarchar(15)
	DECLARE @old_DepartmentCode nvarchar(25)
	DECLARE @DepartmentCode nvarchar(25)
	DECLARE @old_Give13thMonth bit
	DECLARE @Give13thMonth bit
	DECLARE @old_BranchId int
	DECLARE @BranchId int
	DECLARE @old_ContactInfoId int
	DECLARE @ContactInfoId int
	DECLARE @old_IsLWOPDeductSalary bit
	DECLARE @IsLWOPDeductSalary bit
	DECLARE @old_PhotoURL nvarchar(100)
	DECLARE @PhotoURL nvarchar(100)
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Employee_Id,
		@old_Record_Id,
		@Record_Id,
		@old_PersonnelId,
		@PersonnelId,
		@old_EmployeeName,
		@EmployeeName,
		@old_LastName,
		@LastName,
		@old_FirstName,
		@FirstName,
		@old_MiddleName,
		@MiddleName,
		@old_Suffix,
		@Suffix,
		@old_BirthDate,
		@BirthDate,
		@old_DateHired,
		@DateHired,
		@old_DatePermanent,
		@DatePermanent,
		@old_DateSeparated,
		@DateSeparated,
		@old_JobPositionCode,
		@JobPositionCode,
		@old_EmploymentStatus,
		@EmploymentStatus,
		@old_SSSNo,
		@SSSNo,
		@old_GSISNo,
		@GSISNo,
		@old_HDMFNo,
		@HDMFNo,
		@old_PHICNo,
		@PHICNo,
		@old_TIN,
		@TIN,
		@old_CompanyId,
		@CompanyId,
		@old_DepartmentId,
		@DepartmentId,
		@old_DivisionId,
		@DivisionId,
		@old_SectionId,
		@SectionId,
		@old_BankCode,
		@BankCode,
		@old_GroupNumber,
		@GroupNumber,
		@old_HasPayroll,
		@HasPayroll,
		@old_HasPHIC,
		@HasPHIC,
		@old_HasBIR,
		@HasBIR,
		@old_HasHDMF,
		@HasHDMF,
		@old_HasSSS,
		@HasSSS,
		@old_OfficeCode,
		@OfficeCode,
		@old_DivisionCode,
		@DivisionCode,
		@old_Salary,
		@Salary,
		@old_PayType,
		@PayType,
		@old_BankAcctNumber,
		@BankAcctNumber,
		@old_TaxExemptionCode,
		@TaxExemptionCode,
		@old_IsActive,
		@IsActive,
		@old_hasPagIBIG2,
		@hasPagIBIG2,
		@old_hasPagIBIG1,
		@hasPagIBIG1,
		@old_hasGSIS,
		@hasGSIS,
		@old_hasACA,
		@hasACA,
		@old_hasPERA,
		@hasPERA,
		@old_hasCoop,
		@hasCoop,
		@old_Union_Member,
		@Union_Member,
		@old_BatchCode,
		@BatchCode,
		@old_NetPayLimit,
		@NetPayLimit,
		@old_SalaryGrade_ID,
		@SalaryGrade_ID,
		@old_StepIncrement,
		@StepIncrement,
		@old_Photo,
		@Photo,
		@old_EmploymentDate,
		@EmploymentDate,
		@old_GSISNumber,
		@GSISNumber,
		@old_SSSNumber,
		@SSSNumber,
		@old_PHICNumber,
		@PHICNumber,
		@old_HDMFNumber,
		@HDMFNumber,
		@old_DepartmentCode,
		@DepartmentCode,
		@old_Give13thMonth,
		@Give13thMonth,
		@old_BranchId,
		@BranchId,
		@old_ContactInfoId,
		@ContactInfoId,
		@old_IsLWOPDeductSalary,
		@IsLWOPDeductSalary,
		@old_PhotoURL,
		@PhotoURL,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Employee_xpoView_update]
			@Employee_Id,
			@old_Record_Id,
			@Record_Id,
			@old_PersonnelId,
			@PersonnelId,
			@old_EmployeeName,
			@EmployeeName,
			@old_LastName,
			@LastName,
			@old_FirstName,
			@FirstName,
			@old_MiddleName,
			@MiddleName,
			@old_Suffix,
			@Suffix,
			@old_BirthDate,
			@BirthDate,
			@old_DateHired,
			@DateHired,
			@old_DatePermanent,
			@DatePermanent,
			@old_DateSeparated,
			@DateSeparated,
			@old_JobPositionCode,
			@JobPositionCode,
			@old_EmploymentStatus,
			@EmploymentStatus,
			@old_SSSNo,
			@SSSNo,
			@old_GSISNo,
			@GSISNo,
			@old_HDMFNo,
			@HDMFNo,
			@old_PHICNo,
			@PHICNo,
			@old_TIN,
			@TIN,
			@old_CompanyId,
			@CompanyId,
			@old_DepartmentId,
			@DepartmentId,
			@old_DivisionId,
			@DivisionId,
			@old_SectionId,
			@SectionId,
			@old_BankCode,
			@BankCode,
			@old_GroupNumber,
			@GroupNumber,
			@old_HasPayroll,
			@HasPayroll,
			@old_HasPHIC,
			@HasPHIC,
			@old_HasBIR,
			@HasBIR,
			@old_HasHDMF,
			@HasHDMF,
			@old_HasSSS,
			@HasSSS,
			@old_OfficeCode,
			@OfficeCode,
			@old_DivisionCode,
			@DivisionCode,
			@old_Salary,
			@Salary,
			@old_PayType,
			@PayType,
			@old_BankAcctNumber,
			@BankAcctNumber,
			@old_TaxExemptionCode,
			@TaxExemptionCode,
			@old_IsActive,
			@IsActive,
			@old_hasPagIBIG2,
			@hasPagIBIG2,
			@old_hasPagIBIG1,
			@hasPagIBIG1,
			@old_hasGSIS,
			@hasGSIS,
			@old_hasACA,
			@hasACA,
			@old_hasPERA,
			@hasPERA,
			@old_hasCoop,
			@hasCoop,
			@old_Union_Member,
			@Union_Member,
			@old_BatchCode,
			@BatchCode,
			@old_NetPayLimit,
			@NetPayLimit,
			@old_SalaryGrade_ID,
			@SalaryGrade_ID,
			@old_StepIncrement,
			@StepIncrement,
			@old_Photo,
			@Photo,
			@old_EmploymentDate,
			@EmploymentDate,
			@old_GSISNumber,
			@GSISNumber,
			@old_SSSNumber,
			@SSSNumber,
			@old_PHICNumber,
			@PHICNumber,
			@old_HDMFNumber,
			@HDMFNumber,
			@old_DepartmentCode,
			@DepartmentCode,
			@old_Give13thMonth,
			@Give13thMonth,
			@old_BranchId,
			@BranchId,
			@old_ContactInfoId,
			@ContactInfoId,
			@old_IsLWOPDeductSalary,
			@IsLWOPDeductSalary,
			@old_PhotoURL,
			@PhotoURL,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Employee_Id,
			@old_Record_Id,
			@Record_Id,
			@old_PersonnelId,
			@PersonnelId,
			@old_EmployeeName,
			@EmployeeName,
			@old_LastName,
			@LastName,
			@old_FirstName,
			@FirstName,
			@old_MiddleName,
			@MiddleName,
			@old_Suffix,
			@Suffix,
			@old_BirthDate,
			@BirthDate,
			@old_DateHired,
			@DateHired,
			@old_DatePermanent,
			@DatePermanent,
			@old_DateSeparated,
			@DateSeparated,
			@old_JobPositionCode,
			@JobPositionCode,
			@old_EmploymentStatus,
			@EmploymentStatus,
			@old_SSSNo,
			@SSSNo,
			@old_GSISNo,
			@GSISNo,
			@old_HDMFNo,
			@HDMFNo,
			@old_PHICNo,
			@PHICNo,
			@old_TIN,
			@TIN,
			@old_CompanyId,
			@CompanyId,
			@old_DepartmentId,
			@DepartmentId,
			@old_DivisionId,
			@DivisionId,
			@old_SectionId,
			@SectionId,
			@old_BankCode,
			@BankCode,
			@old_GroupNumber,
			@GroupNumber,
			@old_HasPayroll,
			@HasPayroll,
			@old_HasPHIC,
			@HasPHIC,
			@old_HasBIR,
			@HasBIR,
			@old_HasHDMF,
			@HasHDMF,
			@old_HasSSS,
			@HasSSS,
			@old_OfficeCode,
			@OfficeCode,
			@old_DivisionCode,
			@DivisionCode,
			@old_Salary,
			@Salary,
			@old_PayType,
			@PayType,
			@old_BankAcctNumber,
			@BankAcctNumber,
			@old_TaxExemptionCode,
			@TaxExemptionCode,
			@old_IsActive,
			@IsActive,
			@old_hasPagIBIG2,
			@hasPagIBIG2,
			@old_hasPagIBIG1,
			@hasPagIBIG1,
			@old_hasGSIS,
			@hasGSIS,
			@old_hasACA,
			@hasACA,
			@old_hasPERA,
			@hasPERA,
			@old_hasCoop,
			@hasCoop,
			@old_Union_Member,
			@Union_Member,
			@old_BatchCode,
			@BatchCode,
			@old_NetPayLimit,
			@NetPayLimit,
			@old_SalaryGrade_ID,
			@SalaryGrade_ID,
			@old_StepIncrement,
			@StepIncrement,
			@old_Photo,
			@Photo,
			@old_EmploymentDate,
			@EmploymentDate,
			@old_GSISNumber,
			@GSISNumber,
			@old_SSSNumber,
			@SSSNumber,
			@old_PHICNumber,
			@PHICNumber,
			@old_HDMFNumber,
			@HDMFNumber,
			@old_DepartmentCode,
			@DepartmentCode,
			@old_Give13thMonth,
			@Give13thMonth,
			@old_BranchId,
			@BranchId,
			@old_ContactInfoId,
			@ContactInfoId,
			@old_IsLWOPDeductSalary,
			@IsLWOPDeductSalary,
			@old_PhotoURL,
			@PhotoURL,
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
			[Record_Id],
			[Employee_Id],
			[PersonnelId],
			[EmployeeName],
			[LastName],
			[FirstName],
			[MiddleName],
			[Suffix],
			[BirthDate],
			[DateHired],
			[DatePermanent],
			[DateSeparated],
			[JobPositionCode],
			[EmploymentStatus],
			[SSSNo],
			[GSISNo],
			[HDMFNo],
			[PHICNo],
			[TIN],
			[CompanyId],
			[DepartmentId],
			[DivisionId],
			[SectionId],
			[BankCode],
			[GroupNumber],
			[HasPayroll],
			[HasPHIC],
			[HasBIR],
			[HasHDMF],
			[HasSSS],
			[OfficeCode],
			[DivisionCode],
			[Salary],
			[PayType],
			[BankAcctNumber],
			[TaxExemptionCode],
			[IsActive],
			[hasPagIBIG2],
			[hasPagIBIG1],
			[hasGSIS],
			[hasACA],
			[hasPERA],
			[hasCoop],
			[Union_Member],
			[BatchCode],
			[NetPayLimit],
			[SalaryGrade_ID],
			[StepIncrement],
			[Photo],
			[EmploymentDate],
			[GSISNumber],
			[SSSNumber],
			[PHICNumber],
			[HDMFNumber],
			[DepartmentCode],
			[Give13thMonth],
			[BranchId],
			[ContactInfoId],
			[IsLWOPDeductSalary],
			[PhotoURL],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @Record_Id int
	DECLARE @Employee_Id int
	DECLARE @PersonnelId int
	DECLARE @EmployeeName nvarchar(128)
	DECLARE @LastName nvarchar(100)
	DECLARE @FirstName nvarchar(100)
	DECLARE @MiddleName nvarchar(100)
	DECLARE @Suffix nvarchar(50)
	DECLARE @BirthDate datetime
	DECLARE @DateHired datetime
	DECLARE @DatePermanent datetime
	DECLARE @DateSeparated datetime
	DECLARE @JobPositionCode int
	DECLARE @EmploymentStatus nvarchar(15)
	DECLARE @SSSNo nvarchar(15)
	DECLARE @GSISNo nvarchar(15)
	DECLARE @HDMFNo nvarchar(15)
	DECLARE @PHICNo nvarchar(15)
	DECLARE @TIN nvarchar(15)
	DECLARE @CompanyId int
	DECLARE @DepartmentId int
	DECLARE @DivisionId int
	DECLARE @SectionId int
	DECLARE @BankCode nvarchar(15)
	DECLARE @GroupNumber nvarchar(1)
	DECLARE @HasPayroll bit
	DECLARE @HasPHIC bit
	DECLARE @HasBIR bit
	DECLARE @HasHDMF bit
	DECLARE @HasSSS bit
	DECLARE @OfficeCode nvarchar(10)
	DECLARE @DivisionCode nvarchar(25)
	DECLARE @Salary money
	DECLARE @PayType nvarchar(15)
	DECLARE @BankAcctNumber nvarchar(15)
	DECLARE @TaxExemptionCode nvarchar(15)
	DECLARE @IsActive bit
	DECLARE @hasPagIBIG2 bit
	DECLARE @hasPagIBIG1 bit
	DECLARE @hasGSIS bit
	DECLARE @hasACA bit
	DECLARE @hasPERA bit
	DECLARE @hasCoop bit
	DECLARE @Union_Member bit
	DECLARE @BatchCode nvarchar(3)
	DECLARE @NetPayLimit money
	DECLARE @SalaryGrade_ID int
	DECLARE @StepIncrement smallint
	DECLARE @Photo varbinary(max)
	DECLARE @EmploymentDate datetime
	DECLARE @GSISNumber nvarchar(15)
	DECLARE @SSSNumber nvarchar(15)
	DECLARE @PHICNumber nvarchar(15)
	DECLARE @HDMFNumber nvarchar(15)
	DECLARE @DepartmentCode nvarchar(25)
	DECLARE @Give13thMonth bit
	DECLARE @BranchId int
	DECLARE @ContactInfoId int
	DECLARE @IsLWOPDeductSalary bit
	DECLARE @PhotoURL nvarchar(100)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Record_Id,
		@Employee_Id,
		@PersonnelId,
		@EmployeeName,
		@LastName,
		@FirstName,
		@MiddleName,
		@Suffix,
		@BirthDate,
		@DateHired,
		@DatePermanent,
		@DateSeparated,
		@JobPositionCode,
		@EmploymentStatus,
		@SSSNo,
		@GSISNo,
		@HDMFNo,
		@PHICNo,
		@TIN,
		@CompanyId,
		@DepartmentId,
		@DivisionId,
		@SectionId,
		@BankCode,
		@GroupNumber,
		@HasPayroll,
		@HasPHIC,
		@HasBIR,
		@HasHDMF,
		@HasSSS,
		@OfficeCode,
		@DivisionCode,
		@Salary,
		@PayType,
		@BankAcctNumber,
		@TaxExemptionCode,
		@IsActive,
		@hasPagIBIG2,
		@hasPagIBIG1,
		@hasGSIS,
		@hasACA,
		@hasPERA,
		@hasCoop,
		@Union_Member,
		@BatchCode,
		@NetPayLimit,
		@SalaryGrade_ID,
		@StepIncrement,
		@Photo,
		@EmploymentDate,
		@GSISNumber,
		@SSSNumber,
		@PHICNumber,
		@HDMFNumber,
		@DepartmentCode,
		@Give13thMonth,
		@BranchId,
		@ContactInfoId,
		@IsLWOPDeductSalary,
		@PhotoURL,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Employee_xpoView_delete]
			@Employee_Id,
			@Record_Id,
			@PersonnelId,
			@EmployeeName,
			@LastName,
			@FirstName,
			@MiddleName,
			@Suffix,
			@BirthDate,
			@DateHired,
			@DatePermanent,
			@DateSeparated,
			@JobPositionCode,
			@EmploymentStatus,
			@SSSNo,
			@GSISNo,
			@HDMFNo,
			@PHICNo,
			@TIN,
			@CompanyId,
			@DepartmentId,
			@DivisionId,
			@SectionId,
			@BankCode,
			@GroupNumber,
			@HasPayroll,
			@HasPHIC,
			@HasBIR,
			@HasHDMF,
			@HasSSS,
			@OfficeCode,
			@DivisionCode,
			@Salary,
			@PayType,
			@BankAcctNumber,
			@TaxExemptionCode,
			@IsActive,
			@hasPagIBIG2,
			@hasPagIBIG1,
			@hasGSIS,
			@hasACA,
			@hasPERA,
			@hasCoop,
			@Union_Member,
			@BatchCode,
			@NetPayLimit,
			@SalaryGrade_ID,
			@StepIncrement,
			@Photo,
			@EmploymentDate,
			@GSISNumber,
			@SSSNumber,
			@PHICNumber,
			@HDMFNumber,
			@DepartmentCode,
			@Give13thMonth,
			@BranchId,
			@ContactInfoId,
			@IsLWOPDeductSalary,
			@PhotoURL,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Record_Id,
			@Employee_Id,
			@PersonnelId,
			@EmployeeName,
			@LastName,
			@FirstName,
			@MiddleName,
			@Suffix,
			@BirthDate,
			@DateHired,
			@DatePermanent,
			@DateSeparated,
			@JobPositionCode,
			@EmploymentStatus,
			@SSSNo,
			@GSISNo,
			@HDMFNo,
			@PHICNo,
			@TIN,
			@CompanyId,
			@DepartmentId,
			@DivisionId,
			@SectionId,
			@BankCode,
			@GroupNumber,
			@HasPayroll,
			@HasPHIC,
			@HasBIR,
			@HasHDMF,
			@HasSSS,
			@OfficeCode,
			@DivisionCode,
			@Salary,
			@PayType,
			@BankAcctNumber,
			@TaxExemptionCode,
			@IsActive,
			@hasPagIBIG2,
			@hasPagIBIG1,
			@hasGSIS,
			@hasACA,
			@hasPERA,
			@hasCoop,
			@Union_Member,
			@BatchCode,
			@NetPayLimit,
			@SalaryGrade_ID,
			@StepIncrement,
			@Photo,
			@EmploymentDate,
			@GSISNumber,
			@SSSNumber,
			@PHICNumber,
			@HDMFNumber,
			@DepartmentCode,
			@Give13thMonth,
			@BranchId,
			@ContactInfoId,
			@IsLWOPDeductSalary,
			@PhotoURL,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [EmployeeBenefit_xpoView] AS
	SELECT
		[EmployeeBenefitId] AS XpoIdentityColumn,
		[PayType],
		[IncomeId],
		[Amount],
		[BenefitType],
		[EmploymentStatus],
		[EmployeeId],
		[OptimisticLockField],
		[GCRecord]
	FROM [EmployeeBenefit]
GO
CREATE PROCEDURE [sp_EmployeeBenefit_xpoView_insert]
	@XpoIdentityColumn int OUT,
	@PayType nvarchar(15) = null,
	@IncomeId nvarchar(40) = null,
	@Amount money,
	@BenefitType nvarchar(50),
	@EmploymentStatus nvarchar(50),
	@EmployeeId int,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [EmployeeBenefit](
			[PayType],
			[IncomeId],
			[Amount],
			[BenefitType],
			[EmploymentStatus],
			[EmployeeId],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@PayType,
			@IncomeId,
			@Amount,
			@BenefitType,
			@EmploymentStatus,
			@EmployeeId,
			@OptimisticLockField,
			@GCRecord
		);
		SET @XpoIdentityColumn = SCOPE_IDENTITY();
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
CREATE PROCEDURE [sp_EmployeeBenefit_xpoView_update]
	@EmployeeBenefitId int,
	@old_PayType nvarchar(15),
	@PayType nvarchar(15),
	@old_IncomeId nvarchar(40),
	@IncomeId nvarchar(40),
	@old_Amount money,
	@Amount money,
	@old_BenefitType nvarchar(50),
	@BenefitType nvarchar(50),
	@old_EmploymentStatus nvarchar(50),
	@EmploymentStatus nvarchar(50),
	@old_EmployeeId int,
	@EmployeeId int,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [EmployeeBenefit] SET
		[PayType]=@PayType,
		[IncomeId]=@IncomeId,
		[Amount]=@Amount,
		[BenefitType]=@BenefitType,
		[EmploymentStatus]=@EmploymentStatus,
		[EmployeeId]=@EmployeeId,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[EmployeeBenefitId] = @EmployeeBenefitId
GO
CREATE PROCEDURE [sp_EmployeeBenefit_xpoView_delete]
	@EmployeeBenefitId int,
	@old_PayType nvarchar(15),
	@old_IncomeId nvarchar(40),
	@old_Amount money,
	@old_BenefitType nvarchar(50),
	@old_EmploymentStatus nvarchar(50),
	@old_EmployeeId int,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [EmployeeBenefit] WHERE
		[EmployeeBenefitId] = @EmployeeBenefitId
GO
CREATE TRIGGER [t_EmployeeBenefit_xpoView_insert]
ON [EmployeeBenefit_xpoView]
INSTEAD OF INSERT AS
BEGIN
	RAISERROR('Use sp_EmployeeBenefit_xpoView_insert instead', 16, 1, null);
END
GO
CREATE TRIGGER [t_EmployeeBenefit_xpoView_update]
ON [EmployeeBenefit_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[XpoIdentityColumn],
			d.[PayType] as [old_PayType],
			i.[PayType],
			d.[IncomeId] as [old_IncomeId],
			i.[IncomeId],
			d.[Amount] as [old_Amount],
			i.[Amount],
			d.[BenefitType] as [old_BenefitType],
			i.[BenefitType],
			d.[EmploymentStatus] as [old_EmploymentStatus],
			i.[EmploymentStatus],
			d.[EmployeeId] as [old_EmployeeId],
			i.[EmployeeId],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[XpoIdentityColumn] = d.[XpoIdentityColumn]
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @old_PayType nvarchar(15)
	DECLARE @PayType nvarchar(15)
	DECLARE @old_IncomeId nvarchar(40)
	DECLARE @IncomeId nvarchar(40)
	DECLARE @old_Amount money
	DECLARE @Amount money
	DECLARE @old_BenefitType nvarchar(50)
	DECLARE @BenefitType nvarchar(50)
	DECLARE @old_EmploymentStatus nvarchar(50)
	DECLARE @EmploymentStatus nvarchar(50)
	DECLARE @old_EmployeeId int
	DECLARE @EmployeeId int
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@old_PayType,
		@PayType,
		@old_IncomeId,
		@IncomeId,
		@old_Amount,
		@Amount,
		@old_BenefitType,
		@BenefitType,
		@old_EmploymentStatus,
		@EmploymentStatus,
		@old_EmployeeId,
		@EmployeeId,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_EmployeeBenefit_xpoView_update]
			@XpoIdentityColumn,
			@old_PayType,
			@PayType,
			@old_IncomeId,
			@IncomeId,
			@old_Amount,
			@Amount,
			@old_BenefitType,
			@BenefitType,
			@old_EmploymentStatus,
			@EmploymentStatus,
			@old_EmployeeId,
			@EmployeeId,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@old_PayType,
			@PayType,
			@old_IncomeId,
			@IncomeId,
			@old_Amount,
			@Amount,
			@old_BenefitType,
			@BenefitType,
			@old_EmploymentStatus,
			@EmploymentStatus,
			@old_EmployeeId,
			@EmployeeId,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_EmployeeBenefit_xpoView_delete]
ON [EmployeeBenefit_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[XpoIdentityColumn],
			[PayType],
			[IncomeId],
			[Amount],
			[BenefitType],
			[EmploymentStatus],
			[EmployeeId],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @PayType nvarchar(15)
	DECLARE @IncomeId nvarchar(40)
	DECLARE @Amount money
	DECLARE @BenefitType nvarchar(50)
	DECLARE @EmploymentStatus nvarchar(50)
	DECLARE @EmployeeId int
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@PayType,
		@IncomeId,
		@Amount,
		@BenefitType,
		@EmploymentStatus,
		@EmployeeId,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_EmployeeBenefit_xpoView_delete]
			@XpoIdentityColumn,
			@PayType,
			@IncomeId,
			@Amount,
			@BenefitType,
			@EmploymentStatus,
			@EmployeeId,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@PayType,
			@IncomeId,
			@Amount,
			@BenefitType,
			@EmploymentStatus,
			@EmployeeId,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [EmployeeBenefits_xpoView] AS
	SELECT
		[Record_Id] AS XpoIdentityColumn,
		[PayType],
		[Income_Id],
		[Amount],
		[BenefitType],
		[EmploymentStatus],
		[Employee_Id],
		[OfficeCode],
		[DivisionCode],
		[DepartmentCode],
		[SectionCode],
		[OptimisticLockField],
		[GCRecord]
	FROM [EmployeeBenefits]
GO
CREATE PROCEDURE [sp_EmployeeBenefits_xpoView_insert]
	@XpoIdentityColumn int OUT,
	@PayType nvarchar(15),
	@Income_Id nvarchar(40),
	@Amount money,
	@BenefitType nvarchar(50),
	@EmploymentStatus nvarchar(50),
	@Employee_Id int,
	@OfficeCode nvarchar(3),
	@DivisionCode nvarchar(25),
	@DepartmentCode nvarchar(25),
	@SectionCode nvarchar(25),
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [EmployeeBenefits](
			[PayType],
			[Income_Id],
			[Amount],
			[BenefitType],
			[EmploymentStatus],
			[Employee_Id],
			[OfficeCode],
			[DivisionCode],
			[DepartmentCode],
			[SectionCode],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@PayType,
			@Income_Id,
			@Amount,
			@BenefitType,
			@EmploymentStatus,
			@Employee_Id,
			@OfficeCode,
			@DivisionCode,
			@DepartmentCode,
			@SectionCode,
			@OptimisticLockField,
			@GCRecord
		);
		SET @XpoIdentityColumn = SCOPE_IDENTITY();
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
CREATE PROCEDURE [sp_EmployeeBenefits_xpoView_update]
	@Record_Id int,
	@old_PayType nvarchar(15),
	@PayType nvarchar(15),
	@old_Income_Id nvarchar(40),
	@Income_Id nvarchar(40),
	@old_Amount money,
	@Amount money,
	@old_BenefitType nvarchar(50),
	@BenefitType nvarchar(50),
	@old_EmploymentStatus nvarchar(50),
	@EmploymentStatus nvarchar(50),
	@old_Employee_Id int,
	@Employee_Id int,
	@old_OfficeCode nvarchar(3),
	@OfficeCode nvarchar(3),
	@old_DivisionCode nvarchar(25),
	@DivisionCode nvarchar(25),
	@old_DepartmentCode nvarchar(25),
	@DepartmentCode nvarchar(25),
	@old_SectionCode nvarchar(25),
	@SectionCode nvarchar(25),
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [EmployeeBenefits] SET
		[PayType]=@PayType,
		[Income_Id]=@Income_Id,
		[Amount]=@Amount,
		[BenefitType]=@BenefitType,
		[EmploymentStatus]=@EmploymentStatus,
		[Employee_Id]=@Employee_Id,
		[OfficeCode]=@OfficeCode,
		[DivisionCode]=@DivisionCode,
		[DepartmentCode]=@DepartmentCode,
		[SectionCode]=@SectionCode,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[Record_Id] = @Record_Id
GO
CREATE PROCEDURE [sp_EmployeeBenefits_xpoView_delete]
	@Record_Id int,
	@old_PayType nvarchar(15),
	@old_Income_Id nvarchar(40),
	@old_Amount money,
	@old_BenefitType nvarchar(50),
	@old_EmploymentStatus nvarchar(50),
	@old_Employee_Id int,
	@old_OfficeCode nvarchar(3),
	@old_DivisionCode nvarchar(25),
	@old_DepartmentCode nvarchar(25),
	@old_SectionCode nvarchar(25),
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [EmployeeBenefits] WHERE
		[Record_Id] = @Record_Id
GO
CREATE TRIGGER [t_EmployeeBenefits_xpoView_insert]
ON [EmployeeBenefits_xpoView]
INSTEAD OF INSERT AS
BEGIN
	RAISERROR('Use sp_EmployeeBenefits_xpoView_insert instead', 16, 1, null);
END
GO
CREATE TRIGGER [t_EmployeeBenefits_xpoView_update]
ON [EmployeeBenefits_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[XpoIdentityColumn],
			d.[PayType] as [old_PayType],
			i.[PayType],
			d.[Income_Id] as [old_Income_Id],
			i.[Income_Id],
			d.[Amount] as [old_Amount],
			i.[Amount],
			d.[BenefitType] as [old_BenefitType],
			i.[BenefitType],
			d.[EmploymentStatus] as [old_EmploymentStatus],
			i.[EmploymentStatus],
			d.[Employee_Id] as [old_Employee_Id],
			i.[Employee_Id],
			d.[OfficeCode] as [old_OfficeCode],
			i.[OfficeCode],
			d.[DivisionCode] as [old_DivisionCode],
			i.[DivisionCode],
			d.[DepartmentCode] as [old_DepartmentCode],
			i.[DepartmentCode],
			d.[SectionCode] as [old_SectionCode],
			i.[SectionCode],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[XpoIdentityColumn] = d.[XpoIdentityColumn]
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @old_PayType nvarchar(15)
	DECLARE @PayType nvarchar(15)
	DECLARE @old_Income_Id nvarchar(40)
	DECLARE @Income_Id nvarchar(40)
	DECLARE @old_Amount money
	DECLARE @Amount money
	DECLARE @old_BenefitType nvarchar(50)
	DECLARE @BenefitType nvarchar(50)
	DECLARE @old_EmploymentStatus nvarchar(50)
	DECLARE @EmploymentStatus nvarchar(50)
	DECLARE @old_Employee_Id int
	DECLARE @Employee_Id int
	DECLARE @old_OfficeCode nvarchar(3)
	DECLARE @OfficeCode nvarchar(3)
	DECLARE @old_DivisionCode nvarchar(25)
	DECLARE @DivisionCode nvarchar(25)
	DECLARE @old_DepartmentCode nvarchar(25)
	DECLARE @DepartmentCode nvarchar(25)
	DECLARE @old_SectionCode nvarchar(25)
	DECLARE @SectionCode nvarchar(25)
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@old_PayType,
		@PayType,
		@old_Income_Id,
		@Income_Id,
		@old_Amount,
		@Amount,
		@old_BenefitType,
		@BenefitType,
		@old_EmploymentStatus,
		@EmploymentStatus,
		@old_Employee_Id,
		@Employee_Id,
		@old_OfficeCode,
		@OfficeCode,
		@old_DivisionCode,
		@DivisionCode,
		@old_DepartmentCode,
		@DepartmentCode,
		@old_SectionCode,
		@SectionCode,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_EmployeeBenefits_xpoView_update]
			@XpoIdentityColumn,
			@old_PayType,
			@PayType,
			@old_Income_Id,
			@Income_Id,
			@old_Amount,
			@Amount,
			@old_BenefitType,
			@BenefitType,
			@old_EmploymentStatus,
			@EmploymentStatus,
			@old_Employee_Id,
			@Employee_Id,
			@old_OfficeCode,
			@OfficeCode,
			@old_DivisionCode,
			@DivisionCode,
			@old_DepartmentCode,
			@DepartmentCode,
			@old_SectionCode,
			@SectionCode,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@old_PayType,
			@PayType,
			@old_Income_Id,
			@Income_Id,
			@old_Amount,
			@Amount,
			@old_BenefitType,
			@BenefitType,
			@old_EmploymentStatus,
			@EmploymentStatus,
			@old_Employee_Id,
			@Employee_Id,
			@old_OfficeCode,
			@OfficeCode,
			@old_DivisionCode,
			@DivisionCode,
			@old_DepartmentCode,
			@DepartmentCode,
			@old_SectionCode,
			@SectionCode,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_EmployeeBenefits_xpoView_delete]
ON [EmployeeBenefits_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[XpoIdentityColumn],
			[PayType],
			[Income_Id],
			[Amount],
			[BenefitType],
			[EmploymentStatus],
			[Employee_Id],
			[OfficeCode],
			[DivisionCode],
			[DepartmentCode],
			[SectionCode],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @PayType nvarchar(15)
	DECLARE @Income_Id nvarchar(40)
	DECLARE @Amount money
	DECLARE @BenefitType nvarchar(50)
	DECLARE @EmploymentStatus nvarchar(50)
	DECLARE @Employee_Id int
	DECLARE @OfficeCode nvarchar(3)
	DECLARE @DivisionCode nvarchar(25)
	DECLARE @DepartmentCode nvarchar(25)
	DECLARE @SectionCode nvarchar(25)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@PayType,
		@Income_Id,
		@Amount,
		@BenefitType,
		@EmploymentStatus,
		@Employee_Id,
		@OfficeCode,
		@DivisionCode,
		@DepartmentCode,
		@SectionCode,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_EmployeeBenefits_xpoView_delete]
			@XpoIdentityColumn,
			@PayType,
			@Income_Id,
			@Amount,
			@BenefitType,
			@EmploymentStatus,
			@Employee_Id,
			@OfficeCode,
			@DivisionCode,
			@DepartmentCode,
			@SectionCode,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@PayType,
			@Income_Id,
			@Amount,
			@BenefitType,
			@EmploymentStatus,
			@Employee_Id,
			@OfficeCode,
			@DivisionCode,
			@DepartmentCode,
			@SectionCode,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [EmployeePayrollSetup_xpoView] AS
	SELECT
		[EmployeeId],
		[EmployeePayrollId],
		[EmployeeName],
		[MonthlyRate],
		[DailyRate],
		[PayType],
		[hasPayroll],
		[BankAcctNumber],
		[TaxExemptionCode],
		[GroupCode],
		[BankId],
		[IsActive],
		[hasPagIBIG2],
		[hasPagIBIG1],
		[Give13thMonth],
		[hasGSISSS],
		[hasPHIC],
		[hasBIR],
		[NetPayLimit],
		[OptimisticLockField],
		[GCRecord]
	FROM [EmployeePayrollSetup]
GO
CREATE PROCEDURE [sp_EmployeePayrollSetup_xpoView_insert]
	@EmployeeId int,
	@EmployeePayrollId int,
	@EmployeeName nvarchar(30),
	@MonthlyRate money,
	@DailyRate money,
	@PayType nvarchar(15),
	@hasPayroll bit,
	@BankAcctNumber nvarchar(15),
	@TaxExemptionCode nvarchar(15),
	@GroupCode nvarchar(2) = null,
	@BankId int,
	@IsActive bit,
	@hasPagIBIG2 bit,
	@hasPagIBIG1 bit,
	@Give13thMonth bit,
	@hasGSISSS bit,
	@hasPHIC bit,
	@hasBIR bit,
	@NetPayLimit money,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [EmployeePayrollSetup](
			[EmployeeId],
			[EmployeePayrollId],
			[EmployeeName],
			[MonthlyRate],
			[DailyRate],
			[PayType],
			[hasPayroll],
			[BankAcctNumber],
			[TaxExemptionCode],
			[GroupCode],
			[BankId],
			[IsActive],
			[hasPagIBIG2],
			[hasPagIBIG1],
			[Give13thMonth],
			[hasGSISSS],
			[hasPHIC],
			[hasBIR],
			[NetPayLimit],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@EmployeeId,
			@EmployeePayrollId,
			@EmployeeName,
			@MonthlyRate,
			@DailyRate,
			@PayType,
			@hasPayroll,
			@BankAcctNumber,
			@TaxExemptionCode,
			@GroupCode,
			@BankId,
			@IsActive,
			@hasPagIBIG2,
			@hasPagIBIG1,
			@Give13thMonth,
			@hasGSISSS,
			@hasPHIC,
			@hasBIR,
			@NetPayLimit,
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
CREATE PROCEDURE [sp_EmployeePayrollSetup_xpoView_update]
	@EmployeePayrollId int,
	@old_EmployeeId int,
	@EmployeeId int,
	@old_EmployeeName nvarchar(30),
	@EmployeeName nvarchar(30),
	@old_MonthlyRate money,
	@MonthlyRate money,
	@old_DailyRate money,
	@DailyRate money,
	@old_PayType nvarchar(15),
	@PayType nvarchar(15),
	@old_hasPayroll bit,
	@hasPayroll bit,
	@old_BankAcctNumber nvarchar(15),
	@BankAcctNumber nvarchar(15),
	@old_TaxExemptionCode nvarchar(15),
	@TaxExemptionCode nvarchar(15),
	@old_GroupCode nvarchar(2),
	@GroupCode nvarchar(2),
	@old_BankId int,
	@BankId int,
	@old_IsActive bit,
	@IsActive bit,
	@old_hasPagIBIG2 bit,
	@hasPagIBIG2 bit,
	@old_hasPagIBIG1 bit,
	@hasPagIBIG1 bit,
	@old_Give13thMonth bit,
	@Give13thMonth bit,
	@old_hasGSISSS bit,
	@hasGSISSS bit,
	@old_hasPHIC bit,
	@hasPHIC bit,
	@old_hasBIR bit,
	@hasBIR bit,
	@old_NetPayLimit money,
	@NetPayLimit money,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [EmployeePayrollSetup] SET
		[EmployeeId]=@EmployeeId,
		[EmployeeName]=@EmployeeName,
		[MonthlyRate]=@MonthlyRate,
		[DailyRate]=@DailyRate,
		[PayType]=@PayType,
		[hasPayroll]=@hasPayroll,
		[BankAcctNumber]=@BankAcctNumber,
		[TaxExemptionCode]=@TaxExemptionCode,
		[GroupCode]=@GroupCode,
		[BankId]=@BankId,
		[IsActive]=@IsActive,
		[hasPagIBIG2]=@hasPagIBIG2,
		[hasPagIBIG1]=@hasPagIBIG1,
		[Give13thMonth]=@Give13thMonth,
		[hasGSISSS]=@hasGSISSS,
		[hasPHIC]=@hasPHIC,
		[hasBIR]=@hasBIR,
		[NetPayLimit]=@NetPayLimit,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[EmployeePayrollId] = @EmployeePayrollId
GO
CREATE PROCEDURE [sp_EmployeePayrollSetup_xpoView_delete]
	@EmployeePayrollId int,
	@old_EmployeeId int,
	@old_EmployeeName nvarchar(30),
	@old_MonthlyRate money,
	@old_DailyRate money,
	@old_PayType nvarchar(15),
	@old_hasPayroll bit,
	@old_BankAcctNumber nvarchar(15),
	@old_TaxExemptionCode nvarchar(15),
	@old_GroupCode nvarchar(2),
	@old_BankId int,
	@old_IsActive bit,
	@old_hasPagIBIG2 bit,
	@old_hasPagIBIG1 bit,
	@old_Give13thMonth bit,
	@old_hasGSISSS bit,
	@old_hasPHIC bit,
	@old_hasBIR bit,
	@old_NetPayLimit money,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [EmployeePayrollSetup] WHERE
		[EmployeePayrollId] = @EmployeePayrollId
GO
CREATE TRIGGER [t_EmployeePayrollSetup_xpoView_insert]
ON [EmployeePayrollSetup_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[EmployeeId],
			[EmployeePayrollId],
			[EmployeeName],
			[MonthlyRate],
			[DailyRate],
			[PayType],
			[hasPayroll],
			[BankAcctNumber],
			[TaxExemptionCode],
			[GroupCode],
			[BankId],
			[IsActive],
			[hasPagIBIG2],
			[hasPagIBIG1],
			[Give13thMonth],
			[hasGSISSS],
			[hasPHIC],
			[hasBIR],
			[NetPayLimit],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @EmployeeId int
	DECLARE @EmployeePayrollId int
	DECLARE @EmployeeName nvarchar(30)
	DECLARE @MonthlyRate money
	DECLARE @DailyRate money
	DECLARE @PayType nvarchar(15)
	DECLARE @hasPayroll bit
	DECLARE @BankAcctNumber nvarchar(15)
	DECLARE @TaxExemptionCode nvarchar(15)
	DECLARE @GroupCode nvarchar(2)
	DECLARE @BankId int
	DECLARE @IsActive bit
	DECLARE @hasPagIBIG2 bit
	DECLARE @hasPagIBIG1 bit
	DECLARE @Give13thMonth bit
	DECLARE @hasGSISSS bit
	DECLARE @hasPHIC bit
	DECLARE @hasBIR bit
	DECLARE @NetPayLimit money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@EmployeeId,
		@EmployeePayrollId,
		@EmployeeName,
		@MonthlyRate,
		@DailyRate,
		@PayType,
		@hasPayroll,
		@BankAcctNumber,
		@TaxExemptionCode,
		@GroupCode,
		@BankId,
		@IsActive,
		@hasPagIBIG2,
		@hasPagIBIG1,
		@Give13thMonth,
		@hasGSISSS,
		@hasPHIC,
		@hasBIR,
		@NetPayLimit,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_EmployeePayrollSetup_xpoView_insert]
			@EmployeeId,
			@EmployeePayrollId,
			@EmployeeName,
			@MonthlyRate,
			@DailyRate,
			@PayType,
			@hasPayroll,
			@BankAcctNumber,
			@TaxExemptionCode,
			@GroupCode,
			@BankId,
			@IsActive,
			@hasPagIBIG2,
			@hasPagIBIG1,
			@Give13thMonth,
			@hasGSISSS,
			@hasPHIC,
			@hasBIR,
			@NetPayLimit,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@EmployeeId,
			@EmployeePayrollId,
			@EmployeeName,
			@MonthlyRate,
			@DailyRate,
			@PayType,
			@hasPayroll,
			@BankAcctNumber,
			@TaxExemptionCode,
			@GroupCode,
			@BankId,
			@IsActive,
			@hasPagIBIG2,
			@hasPagIBIG1,
			@Give13thMonth,
			@hasGSISSS,
			@hasPHIC,
			@hasBIR,
			@NetPayLimit,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_EmployeePayrollSetup_xpoView_update]
ON [EmployeePayrollSetup_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[EmployeePayrollId],
			d.[EmployeeId] as [old_EmployeeId],
			i.[EmployeeId],
			d.[EmployeeName] as [old_EmployeeName],
			i.[EmployeeName],
			d.[MonthlyRate] as [old_MonthlyRate],
			i.[MonthlyRate],
			d.[DailyRate] as [old_DailyRate],
			i.[DailyRate],
			d.[PayType] as [old_PayType],
			i.[PayType],
			d.[hasPayroll] as [old_hasPayroll],
			i.[hasPayroll],
			d.[BankAcctNumber] as [old_BankAcctNumber],
			i.[BankAcctNumber],
			d.[TaxExemptionCode] as [old_TaxExemptionCode],
			i.[TaxExemptionCode],
			d.[GroupCode] as [old_GroupCode],
			i.[GroupCode],
			d.[BankId] as [old_BankId],
			i.[BankId],
			d.[IsActive] as [old_IsActive],
			i.[IsActive],
			d.[hasPagIBIG2] as [old_hasPagIBIG2],
			i.[hasPagIBIG2],
			d.[hasPagIBIG1] as [old_hasPagIBIG1],
			i.[hasPagIBIG1],
			d.[Give13thMonth] as [old_Give13thMonth],
			i.[Give13thMonth],
			d.[hasGSISSS] as [old_hasGSISSS],
			i.[hasGSISSS],
			d.[hasPHIC] as [old_hasPHIC],
			i.[hasPHIC],
			d.[hasBIR] as [old_hasBIR],
			i.[hasBIR],
			d.[NetPayLimit] as [old_NetPayLimit],
			i.[NetPayLimit],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[EmployeePayrollId] = d.[EmployeePayrollId]
	OPEN @cur
	DECLARE @EmployeePayrollId int
	DECLARE @old_EmployeeId int
	DECLARE @EmployeeId int
	DECLARE @old_EmployeeName nvarchar(30)
	DECLARE @EmployeeName nvarchar(30)
	DECLARE @old_MonthlyRate money
	DECLARE @MonthlyRate money
	DECLARE @old_DailyRate money
	DECLARE @DailyRate money
	DECLARE @old_PayType nvarchar(15)
	DECLARE @PayType nvarchar(15)
	DECLARE @old_hasPayroll bit
	DECLARE @hasPayroll bit
	DECLARE @old_BankAcctNumber nvarchar(15)
	DECLARE @BankAcctNumber nvarchar(15)
	DECLARE @old_TaxExemptionCode nvarchar(15)
	DECLARE @TaxExemptionCode nvarchar(15)
	DECLARE @old_GroupCode nvarchar(2)
	DECLARE @GroupCode nvarchar(2)
	DECLARE @old_BankId int
	DECLARE @BankId int
	DECLARE @old_IsActive bit
	DECLARE @IsActive bit
	DECLARE @old_hasPagIBIG2 bit
	DECLARE @hasPagIBIG2 bit
	DECLARE @old_hasPagIBIG1 bit
	DECLARE @hasPagIBIG1 bit
	DECLARE @old_Give13thMonth bit
	DECLARE @Give13thMonth bit
	DECLARE @old_hasGSISSS bit
	DECLARE @hasGSISSS bit
	DECLARE @old_hasPHIC bit
	DECLARE @hasPHIC bit
	DECLARE @old_hasBIR bit
	DECLARE @hasBIR bit
	DECLARE @old_NetPayLimit money
	DECLARE @NetPayLimit money
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@EmployeePayrollId,
		@old_EmployeeId,
		@EmployeeId,
		@old_EmployeeName,
		@EmployeeName,
		@old_MonthlyRate,
		@MonthlyRate,
		@old_DailyRate,
		@DailyRate,
		@old_PayType,
		@PayType,
		@old_hasPayroll,
		@hasPayroll,
		@old_BankAcctNumber,
		@BankAcctNumber,
		@old_TaxExemptionCode,
		@TaxExemptionCode,
		@old_GroupCode,
		@GroupCode,
		@old_BankId,
		@BankId,
		@old_IsActive,
		@IsActive,
		@old_hasPagIBIG2,
		@hasPagIBIG2,
		@old_hasPagIBIG1,
		@hasPagIBIG1,
		@old_Give13thMonth,
		@Give13thMonth,
		@old_hasGSISSS,
		@hasGSISSS,
		@old_hasPHIC,
		@hasPHIC,
		@old_hasBIR,
		@hasBIR,
		@old_NetPayLimit,
		@NetPayLimit,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_EmployeePayrollSetup_xpoView_update]
			@EmployeePayrollId,
			@old_EmployeeId,
			@EmployeeId,
			@old_EmployeeName,
			@EmployeeName,
			@old_MonthlyRate,
			@MonthlyRate,
			@old_DailyRate,
			@DailyRate,
			@old_PayType,
			@PayType,
			@old_hasPayroll,
			@hasPayroll,
			@old_BankAcctNumber,
			@BankAcctNumber,
			@old_TaxExemptionCode,
			@TaxExemptionCode,
			@old_GroupCode,
			@GroupCode,
			@old_BankId,
			@BankId,
			@old_IsActive,
			@IsActive,
			@old_hasPagIBIG2,
			@hasPagIBIG2,
			@old_hasPagIBIG1,
			@hasPagIBIG1,
			@old_Give13thMonth,
			@Give13thMonth,
			@old_hasGSISSS,
			@hasGSISSS,
			@old_hasPHIC,
			@hasPHIC,
			@old_hasBIR,
			@hasBIR,
			@old_NetPayLimit,
			@NetPayLimit,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@EmployeePayrollId,
			@old_EmployeeId,
			@EmployeeId,
			@old_EmployeeName,
			@EmployeeName,
			@old_MonthlyRate,
			@MonthlyRate,
			@old_DailyRate,
			@DailyRate,
			@old_PayType,
			@PayType,
			@old_hasPayroll,
			@hasPayroll,
			@old_BankAcctNumber,
			@BankAcctNumber,
			@old_TaxExemptionCode,
			@TaxExemptionCode,
			@old_GroupCode,
			@GroupCode,
			@old_BankId,
			@BankId,
			@old_IsActive,
			@IsActive,
			@old_hasPagIBIG2,
			@hasPagIBIG2,
			@old_hasPagIBIG1,
			@hasPagIBIG1,
			@old_Give13thMonth,
			@Give13thMonth,
			@old_hasGSISSS,
			@hasGSISSS,
			@old_hasPHIC,
			@hasPHIC,
			@old_hasBIR,
			@hasBIR,
			@old_NetPayLimit,
			@NetPayLimit,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_EmployeePayrollSetup_xpoView_delete]
ON [EmployeePayrollSetup_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[EmployeeId],
			[EmployeePayrollId],
			[EmployeeName],
			[MonthlyRate],
			[DailyRate],
			[PayType],
			[hasPayroll],
			[BankAcctNumber],
			[TaxExemptionCode],
			[GroupCode],
			[BankId],
			[IsActive],
			[hasPagIBIG2],
			[hasPagIBIG1],
			[Give13thMonth],
			[hasGSISSS],
			[hasPHIC],
			[hasBIR],
			[NetPayLimit],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @EmployeeId int
	DECLARE @EmployeePayrollId int
	DECLARE @EmployeeName nvarchar(30)
	DECLARE @MonthlyRate money
	DECLARE @DailyRate money
	DECLARE @PayType nvarchar(15)
	DECLARE @hasPayroll bit
	DECLARE @BankAcctNumber nvarchar(15)
	DECLARE @TaxExemptionCode nvarchar(15)
	DECLARE @GroupCode nvarchar(2)
	DECLARE @BankId int
	DECLARE @IsActive bit
	DECLARE @hasPagIBIG2 bit
	DECLARE @hasPagIBIG1 bit
	DECLARE @Give13thMonth bit
	DECLARE @hasGSISSS bit
	DECLARE @hasPHIC bit
	DECLARE @hasBIR bit
	DECLARE @NetPayLimit money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@EmployeeId,
		@EmployeePayrollId,
		@EmployeeName,
		@MonthlyRate,
		@DailyRate,
		@PayType,
		@hasPayroll,
		@BankAcctNumber,
		@TaxExemptionCode,
		@GroupCode,
		@BankId,
		@IsActive,
		@hasPagIBIG2,
		@hasPagIBIG1,
		@Give13thMonth,
		@hasGSISSS,
		@hasPHIC,
		@hasBIR,
		@NetPayLimit,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_EmployeePayrollSetup_xpoView_delete]
			@EmployeePayrollId,
			@EmployeeId,
			@EmployeeName,
			@MonthlyRate,
			@DailyRate,
			@PayType,
			@hasPayroll,
			@BankAcctNumber,
			@TaxExemptionCode,
			@GroupCode,
			@BankId,
			@IsActive,
			@hasPagIBIG2,
			@hasPagIBIG1,
			@Give13thMonth,
			@hasGSISSS,
			@hasPHIC,
			@hasBIR,
			@NetPayLimit,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@EmployeeId,
			@EmployeePayrollId,
			@EmployeeName,
			@MonthlyRate,
			@DailyRate,
			@PayType,
			@hasPayroll,
			@BankAcctNumber,
			@TaxExemptionCode,
			@GroupCode,
			@BankId,
			@IsActive,
			@hasPagIBIG2,
			@hasPagIBIG1,
			@Give13thMonth,
			@hasGSISSS,
			@hasPHIC,
			@hasBIR,
			@NetPayLimit,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [Employment_xpoView] AS
	SELECT
		[EmploymentStatus],
		[OptimisticLockField],
		[GCRecord]
	FROM [Employment]
GO
CREATE PROCEDURE [sp_Employment_xpoView_insert]
	@EmploymentStatus nvarchar(15),
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [Employment](
			[EmploymentStatus],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@EmploymentStatus,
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
CREATE PROCEDURE [sp_Employment_xpoView_update]
	@EmploymentStatus nvarchar(15),
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [Employment] SET
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[EmploymentStatus] = @EmploymentStatus
GO
CREATE PROCEDURE [sp_Employment_xpoView_delete]
	@EmploymentStatus nvarchar(15),
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [Employment] WHERE
		[EmploymentStatus] = @EmploymentStatus
GO
CREATE TRIGGER [t_Employment_xpoView_insert]
ON [Employment_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[EmploymentStatus],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @EmploymentStatus nvarchar(15)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@EmploymentStatus,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Employment_xpoView_insert]
			@EmploymentStatus,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@EmploymentStatus,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_Employment_xpoView_update]
ON [Employment_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[EmploymentStatus],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[EmploymentStatus] = d.[EmploymentStatus]
	OPEN @cur
	DECLARE @EmploymentStatus nvarchar(15)
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@EmploymentStatus,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Employment_xpoView_update]
			@EmploymentStatus,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@EmploymentStatus,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_Employment_xpoView_delete]
ON [Employment_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[EmploymentStatus],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @EmploymentStatus nvarchar(15)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@EmploymentStatus,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Employment_xpoView_delete]
			@EmploymentStatus,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@EmploymentStatus,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [EmploymentLog_xpoView] AS
	SELECT
		[EmploymentLogId] AS XpoIdentityColumn,
		[EmployeeId],
		[StartDate],
		[EndDate],
		[Salary],
		[PayType],
		[PersonnelActionId],
		[EmploymentStatus],
		[DocumentId],
		[DocNo],
		[OptimisticLockField],
		[GCRecord]
	FROM [EmploymentLog]
GO
CREATE PROCEDURE [sp_EmploymentLog_xpoView_insert]
	@XpoIdentityColumn int OUT,
	@EmployeeId int,
	@StartDate datetime,
	@EndDate datetime,
	@Salary money,
	@PayType nvarchar(50),
	@PersonnelActionId smallint,
	@EmploymentStatus nvarchar(15) = null,
	@DocumentId int,
	@DocNo nvarchar(10),
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [EmploymentLog](
			[EmployeeId],
			[StartDate],
			[EndDate],
			[Salary],
			[PayType],
			[PersonnelActionId],
			[EmploymentStatus],
			[DocumentId],
			[DocNo],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@EmployeeId,
			@StartDate,
			@EndDate,
			@Salary,
			@PayType,
			@PersonnelActionId,
			@EmploymentStatus,
			@DocumentId,
			@DocNo,
			@OptimisticLockField,
			@GCRecord
		);
		SET @XpoIdentityColumn = SCOPE_IDENTITY();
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
CREATE PROCEDURE [sp_EmploymentLog_xpoView_update]
	@EmploymentLogId int,
	@old_EmployeeId int,
	@EmployeeId int,
	@old_StartDate datetime,
	@StartDate datetime,
	@old_EndDate datetime,
	@EndDate datetime,
	@old_Salary money,
	@Salary money,
	@old_PayType nvarchar(50),
	@PayType nvarchar(50),
	@old_PersonnelActionId smallint,
	@PersonnelActionId smallint,
	@old_EmploymentStatus nvarchar(15),
	@EmploymentStatus nvarchar(15),
	@old_DocumentId int,
	@DocumentId int,
	@old_DocNo nvarchar(10),
	@DocNo nvarchar(10),
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [EmploymentLog] SET
		[EmployeeId]=@EmployeeId,
		[StartDate]=@StartDate,
		[EndDate]=@EndDate,
		[Salary]=@Salary,
		[PayType]=@PayType,
		[PersonnelActionId]=@PersonnelActionId,
		[EmploymentStatus]=@EmploymentStatus,
		[DocumentId]=@DocumentId,
		[DocNo]=@DocNo,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[EmploymentLogId] = @EmploymentLogId
GO
CREATE PROCEDURE [sp_EmploymentLog_xpoView_delete]
	@EmploymentLogId int,
	@old_EmployeeId int,
	@old_StartDate datetime,
	@old_EndDate datetime,
	@old_Salary money,
	@old_PayType nvarchar(50),
	@old_PersonnelActionId smallint,
	@old_EmploymentStatus nvarchar(15),
	@old_DocumentId int,
	@old_DocNo nvarchar(10),
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [EmploymentLog] WHERE
		[EmploymentLogId] = @EmploymentLogId
GO
CREATE TRIGGER [t_EmploymentLog_xpoView_insert]
ON [EmploymentLog_xpoView]
INSTEAD OF INSERT AS
BEGIN
	RAISERROR('Use sp_EmploymentLog_xpoView_insert instead', 16, 1, null);
END
GO
CREATE TRIGGER [t_EmploymentLog_xpoView_update]
ON [EmploymentLog_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[XpoIdentityColumn],
			d.[EmployeeId] as [old_EmployeeId],
			i.[EmployeeId],
			d.[StartDate] as [old_StartDate],
			i.[StartDate],
			d.[EndDate] as [old_EndDate],
			i.[EndDate],
			d.[Salary] as [old_Salary],
			i.[Salary],
			d.[PayType] as [old_PayType],
			i.[PayType],
			d.[PersonnelActionId] as [old_PersonnelActionId],
			i.[PersonnelActionId],
			d.[EmploymentStatus] as [old_EmploymentStatus],
			i.[EmploymentStatus],
			d.[DocumentId] as [old_DocumentId],
			i.[DocumentId],
			d.[DocNo] as [old_DocNo],
			i.[DocNo],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[XpoIdentityColumn] = d.[XpoIdentityColumn]
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @old_EmployeeId int
	DECLARE @EmployeeId int
	DECLARE @old_StartDate datetime
	DECLARE @StartDate datetime
	DECLARE @old_EndDate datetime
	DECLARE @EndDate datetime
	DECLARE @old_Salary money
	DECLARE @Salary money
	DECLARE @old_PayType nvarchar(50)
	DECLARE @PayType nvarchar(50)
	DECLARE @old_PersonnelActionId smallint
	DECLARE @PersonnelActionId smallint
	DECLARE @old_EmploymentStatus nvarchar(15)
	DECLARE @EmploymentStatus nvarchar(15)
	DECLARE @old_DocumentId int
	DECLARE @DocumentId int
	DECLARE @old_DocNo nvarchar(10)
	DECLARE @DocNo nvarchar(10)
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@old_EmployeeId,
		@EmployeeId,
		@old_StartDate,
		@StartDate,
		@old_EndDate,
		@EndDate,
		@old_Salary,
		@Salary,
		@old_PayType,
		@PayType,
		@old_PersonnelActionId,
		@PersonnelActionId,
		@old_EmploymentStatus,
		@EmploymentStatus,
		@old_DocumentId,
		@DocumentId,
		@old_DocNo,
		@DocNo,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_EmploymentLog_xpoView_update]
			@XpoIdentityColumn,
			@old_EmployeeId,
			@EmployeeId,
			@old_StartDate,
			@StartDate,
			@old_EndDate,
			@EndDate,
			@old_Salary,
			@Salary,
			@old_PayType,
			@PayType,
			@old_PersonnelActionId,
			@PersonnelActionId,
			@old_EmploymentStatus,
			@EmploymentStatus,
			@old_DocumentId,
			@DocumentId,
			@old_DocNo,
			@DocNo,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@old_EmployeeId,
			@EmployeeId,
			@old_StartDate,
			@StartDate,
			@old_EndDate,
			@EndDate,
			@old_Salary,
			@Salary,
			@old_PayType,
			@PayType,
			@old_PersonnelActionId,
			@PersonnelActionId,
			@old_EmploymentStatus,
			@EmploymentStatus,
			@old_DocumentId,
			@DocumentId,
			@old_DocNo,
			@DocNo,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_EmploymentLog_xpoView_delete]
ON [EmploymentLog_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[XpoIdentityColumn],
			[EmployeeId],
			[StartDate],
			[EndDate],
			[Salary],
			[PayType],
			[PersonnelActionId],
			[EmploymentStatus],
			[DocumentId],
			[DocNo],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @EmployeeId int
	DECLARE @StartDate datetime
	DECLARE @EndDate datetime
	DECLARE @Salary money
	DECLARE @PayType nvarchar(50)
	DECLARE @PersonnelActionId smallint
	DECLARE @EmploymentStatus nvarchar(15)
	DECLARE @DocumentId int
	DECLARE @DocNo nvarchar(10)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@EmployeeId,
		@StartDate,
		@EndDate,
		@Salary,
		@PayType,
		@PersonnelActionId,
		@EmploymentStatus,
		@DocumentId,
		@DocNo,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_EmploymentLog_xpoView_delete]
			@XpoIdentityColumn,
			@EmployeeId,
			@StartDate,
			@EndDate,
			@Salary,
			@PayType,
			@PersonnelActionId,
			@EmploymentStatus,
			@DocumentId,
			@DocNo,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@EmployeeId,
			@StartDate,
			@EndDate,
			@Salary,
			@PayType,
			@PersonnelActionId,
			@EmploymentStatus,
			@DocumentId,
			@DocNo,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [ExpenseAccount_xpoView] AS
	SELECT
		[AccountId],
		[AccountCode],
		[AccountTitle],
		[OptimisticLockField],
		[GCRecord]
	FROM [ExpenseAccount]
GO
CREATE PROCEDURE [sp_ExpenseAccount_xpoView_insert]
	@AccountId int,
	@AccountCode nvarchar(3),
	@AccountTitle nvarchar(50),
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [ExpenseAccount](
			[AccountId],
			[AccountCode],
			[AccountTitle],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@AccountId,
			@AccountCode,
			@AccountTitle,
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
CREATE PROCEDURE [sp_ExpenseAccount_xpoView_update]
	@AccountId int,
	@old_AccountCode nvarchar(3),
	@AccountCode nvarchar(3),
	@old_AccountTitle nvarchar(50),
	@AccountTitle nvarchar(50),
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [ExpenseAccount] SET
		[AccountCode]=@AccountCode,
		[AccountTitle]=@AccountTitle,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[AccountId] = @AccountId
GO
CREATE PROCEDURE [sp_ExpenseAccount_xpoView_delete]
	@AccountId int,
	@old_AccountCode nvarchar(3),
	@old_AccountTitle nvarchar(50),
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [ExpenseAccount] WHERE
		[AccountId] = @AccountId
GO
CREATE TRIGGER [t_ExpenseAccount_xpoView_insert]
ON [ExpenseAccount_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[AccountId],
			[AccountCode],
			[AccountTitle],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @AccountId int
	DECLARE @AccountCode nvarchar(3)
	DECLARE @AccountTitle nvarchar(50)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@AccountId,
		@AccountCode,
		@AccountTitle,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_ExpenseAccount_xpoView_insert]
			@AccountId,
			@AccountCode,
			@AccountTitle,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@AccountId,
			@AccountCode,
			@AccountTitle,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_ExpenseAccount_xpoView_update]
ON [ExpenseAccount_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[AccountId],
			d.[AccountCode] as [old_AccountCode],
			i.[AccountCode],
			d.[AccountTitle] as [old_AccountTitle],
			i.[AccountTitle],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[AccountId] = d.[AccountId]
	OPEN @cur
	DECLARE @AccountId int
	DECLARE @old_AccountCode nvarchar(3)
	DECLARE @AccountCode nvarchar(3)
	DECLARE @old_AccountTitle nvarchar(50)
	DECLARE @AccountTitle nvarchar(50)
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@AccountId,
		@old_AccountCode,
		@AccountCode,
		@old_AccountTitle,
		@AccountTitle,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_ExpenseAccount_xpoView_update]
			@AccountId,
			@old_AccountCode,
			@AccountCode,
			@old_AccountTitle,
			@AccountTitle,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@AccountId,
			@old_AccountCode,
			@AccountCode,
			@old_AccountTitle,
			@AccountTitle,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_ExpenseAccount_xpoView_delete]
ON [ExpenseAccount_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[AccountId],
			[AccountCode],
			[AccountTitle],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @AccountId int
	DECLARE @AccountCode nvarchar(3)
	DECLARE @AccountTitle nvarchar(50)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@AccountId,
		@AccountCode,
		@AccountTitle,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_ExpenseAccount_xpoView_delete]
			@AccountId,
			@AccountCode,
			@AccountTitle,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@AccountId,
			@AccountCode,
			@AccountTitle,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [FinalTaxSetup_xpoView] AS
	SELECT
		[MinimumTaxableAmount],
		[MaximumTaxableAmount],
		[RecordId],
		[BaseTaxAmount],
		[ExcessTaxPercentRate],
		[OptimisticLockField],
		[GCRecord]
	FROM [FinalTaxSetup]
GO
CREATE PROCEDURE [sp_FinalTaxSetup_xpoView_insert]
	@MinimumTaxableAmount money,
	@MaximumTaxableAmount money,
	@RecordId int,
	@BaseTaxAmount money,
	@ExcessTaxPercentRate money,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [FinalTaxSetup](
			[MinimumTaxableAmount],
			[MaximumTaxableAmount],
			[RecordId],
			[BaseTaxAmount],
			[ExcessTaxPercentRate],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@MinimumTaxableAmount,
			@MaximumTaxableAmount,
			@RecordId,
			@BaseTaxAmount,
			@ExcessTaxPercentRate,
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
CREATE PROCEDURE [sp_FinalTaxSetup_xpoView_update]
	@MinimumTaxableAmount money,
	@MaximumTaxableAmount money,
	@old_RecordId int,
	@RecordId int,
	@old_BaseTaxAmount money,
	@BaseTaxAmount money,
	@old_ExcessTaxPercentRate money,
	@ExcessTaxPercentRate money,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [FinalTaxSetup] SET
		[RecordId]=@RecordId,
		[BaseTaxAmount]=@BaseTaxAmount,
		[ExcessTaxPercentRate]=@ExcessTaxPercentRate,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[MinimumTaxableAmount] = @MinimumTaxableAmount AND
		[MaximumTaxableAmount] = @MaximumTaxableAmount
GO
CREATE PROCEDURE [sp_FinalTaxSetup_xpoView_delete]
	@MinimumTaxableAmount money,
	@MaximumTaxableAmount money,
	@old_RecordId int,
	@old_BaseTaxAmount money,
	@old_ExcessTaxPercentRate money,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [FinalTaxSetup] WHERE
		[MinimumTaxableAmount] = @MinimumTaxableAmount AND
		[MaximumTaxableAmount] = @MaximumTaxableAmount
GO
CREATE TRIGGER [t_FinalTaxSetup_xpoView_insert]
ON [FinalTaxSetup_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[MinimumTaxableAmount],
			[MaximumTaxableAmount],
			[RecordId],
			[BaseTaxAmount],
			[ExcessTaxPercentRate],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @MinimumTaxableAmount money
	DECLARE @MaximumTaxableAmount money
	DECLARE @RecordId int
	DECLARE @BaseTaxAmount money
	DECLARE @ExcessTaxPercentRate money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@MinimumTaxableAmount,
		@MaximumTaxableAmount,
		@RecordId,
		@BaseTaxAmount,
		@ExcessTaxPercentRate,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_FinalTaxSetup_xpoView_insert]
			@MinimumTaxableAmount,
			@MaximumTaxableAmount,
			@RecordId,
			@BaseTaxAmount,
			@ExcessTaxPercentRate,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@MinimumTaxableAmount,
			@MaximumTaxableAmount,
			@RecordId,
			@BaseTaxAmount,
			@ExcessTaxPercentRate,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_FinalTaxSetup_xpoView_update]
ON [FinalTaxSetup_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[MinimumTaxableAmount],
			i.[MaximumTaxableAmount],
			d.[RecordId] as [old_RecordId],
			i.[RecordId],
			d.[BaseTaxAmount] as [old_BaseTaxAmount],
			i.[BaseTaxAmount],
			d.[ExcessTaxPercentRate] as [old_ExcessTaxPercentRate],
			i.[ExcessTaxPercentRate],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[MinimumTaxableAmount] = d.[MinimumTaxableAmount] AND
				i.[MaximumTaxableAmount] = d.[MaximumTaxableAmount]
	OPEN @cur
	DECLARE @MinimumTaxableAmount money
	DECLARE @MaximumTaxableAmount money
	DECLARE @old_RecordId int
	DECLARE @RecordId int
	DECLARE @old_BaseTaxAmount money
	DECLARE @BaseTaxAmount money
	DECLARE @old_ExcessTaxPercentRate money
	DECLARE @ExcessTaxPercentRate money
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@MinimumTaxableAmount,
		@MaximumTaxableAmount,
		@old_RecordId,
		@RecordId,
		@old_BaseTaxAmount,
		@BaseTaxAmount,
		@old_ExcessTaxPercentRate,
		@ExcessTaxPercentRate,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_FinalTaxSetup_xpoView_update]
			@MinimumTaxableAmount,
			@MaximumTaxableAmount,
			@old_RecordId,
			@RecordId,
			@old_BaseTaxAmount,
			@BaseTaxAmount,
			@old_ExcessTaxPercentRate,
			@ExcessTaxPercentRate,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@MinimumTaxableAmount,
			@MaximumTaxableAmount,
			@old_RecordId,
			@RecordId,
			@old_BaseTaxAmount,
			@BaseTaxAmount,
			@old_ExcessTaxPercentRate,
			@ExcessTaxPercentRate,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_FinalTaxSetup_xpoView_delete]
ON [FinalTaxSetup_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[MinimumTaxableAmount],
			[MaximumTaxableAmount],
			[RecordId],
			[BaseTaxAmount],
			[ExcessTaxPercentRate],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @MinimumTaxableAmount money
	DECLARE @MaximumTaxableAmount money
	DECLARE @RecordId int
	DECLARE @BaseTaxAmount money
	DECLARE @ExcessTaxPercentRate money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@MinimumTaxableAmount,
		@MaximumTaxableAmount,
		@RecordId,
		@BaseTaxAmount,
		@ExcessTaxPercentRate,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_FinalTaxSetup_xpoView_delete]
			@MinimumTaxableAmount,
			@MaximumTaxableAmount,
			@RecordId,
			@BaseTaxAmount,
			@ExcessTaxPercentRate,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@MinimumTaxableAmount,
			@MaximumTaxableAmount,
			@RecordId,
			@BaseTaxAmount,
			@ExcessTaxPercentRate,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [GSIS_xpoView] AS
	SELECT
		[Record_ID] AS XpoIdentityColumn,
		[BaseSalary],
		[MaximumSalary],
		[BaseEmployeeShareRate],
		[ExcessEmployeeShareRate],
		[GovernmentShareRate],
		[EmployeesCompensationShare],
		[OptimisticLockField],
		[GCRecord]
	FROM [GSIS]
GO
CREATE PROCEDURE [sp_GSIS_xpoView_insert]
	@XpoIdentityColumn int OUT,
	@BaseSalary money,
	@MaximumSalary money,
	@BaseEmployeeShareRate double precision,
	@ExcessEmployeeShareRate double precision,
	@GovernmentShareRate double precision,
	@EmployeesCompensationShare money,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [GSIS](
			[BaseSalary],
			[MaximumSalary],
			[BaseEmployeeShareRate],
			[ExcessEmployeeShareRate],
			[GovernmentShareRate],
			[EmployeesCompensationShare],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@BaseSalary,
			@MaximumSalary,
			@BaseEmployeeShareRate,
			@ExcessEmployeeShareRate,
			@GovernmentShareRate,
			@EmployeesCompensationShare,
			@OptimisticLockField,
			@GCRecord
		);
		SET @XpoIdentityColumn = SCOPE_IDENTITY();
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
CREATE PROCEDURE [sp_GSIS_xpoView_update]
	@Record_ID int,
	@old_BaseSalary money,
	@BaseSalary money,
	@old_MaximumSalary money,
	@MaximumSalary money,
	@old_BaseEmployeeShareRate double precision,
	@BaseEmployeeShareRate double precision,
	@old_ExcessEmployeeShareRate double precision,
	@ExcessEmployeeShareRate double precision,
	@old_GovernmentShareRate double precision,
	@GovernmentShareRate double precision,
	@old_EmployeesCompensationShare money,
	@EmployeesCompensationShare money,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [GSIS] SET
		[BaseSalary]=@BaseSalary,
		[MaximumSalary]=@MaximumSalary,
		[BaseEmployeeShareRate]=@BaseEmployeeShareRate,
		[ExcessEmployeeShareRate]=@ExcessEmployeeShareRate,
		[GovernmentShareRate]=@GovernmentShareRate,
		[EmployeesCompensationShare]=@EmployeesCompensationShare,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[Record_ID] = @Record_ID
GO
CREATE PROCEDURE [sp_GSIS_xpoView_delete]
	@Record_ID int,
	@old_BaseSalary money,
	@old_MaximumSalary money,
	@old_BaseEmployeeShareRate double precision,
	@old_ExcessEmployeeShareRate double precision,
	@old_GovernmentShareRate double precision,
	@old_EmployeesCompensationShare money,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [GSIS] WHERE
		[Record_ID] = @Record_ID
GO
CREATE TRIGGER [t_GSIS_xpoView_insert]
ON [GSIS_xpoView]
INSTEAD OF INSERT AS
BEGIN
	RAISERROR('Use sp_GSIS_xpoView_insert instead', 16, 1, null);
END
GO
CREATE TRIGGER [t_GSIS_xpoView_update]
ON [GSIS_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[XpoIdentityColumn],
			d.[BaseSalary] as [old_BaseSalary],
			i.[BaseSalary],
			d.[MaximumSalary] as [old_MaximumSalary],
			i.[MaximumSalary],
			d.[BaseEmployeeShareRate] as [old_BaseEmployeeShareRate],
			i.[BaseEmployeeShareRate],
			d.[ExcessEmployeeShareRate] as [old_ExcessEmployeeShareRate],
			i.[ExcessEmployeeShareRate],
			d.[GovernmentShareRate] as [old_GovernmentShareRate],
			i.[GovernmentShareRate],
			d.[EmployeesCompensationShare] as [old_EmployeesCompensationShare],
			i.[EmployeesCompensationShare],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[XpoIdentityColumn] = d.[XpoIdentityColumn]
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @old_BaseSalary money
	DECLARE @BaseSalary money
	DECLARE @old_MaximumSalary money
	DECLARE @MaximumSalary money
	DECLARE @old_BaseEmployeeShareRate double precision
	DECLARE @BaseEmployeeShareRate double precision
	DECLARE @old_ExcessEmployeeShareRate double precision
	DECLARE @ExcessEmployeeShareRate double precision
	DECLARE @old_GovernmentShareRate double precision
	DECLARE @GovernmentShareRate double precision
	DECLARE @old_EmployeesCompensationShare money
	DECLARE @EmployeesCompensationShare money
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@old_BaseSalary,
		@BaseSalary,
		@old_MaximumSalary,
		@MaximumSalary,
		@old_BaseEmployeeShareRate,
		@BaseEmployeeShareRate,
		@old_ExcessEmployeeShareRate,
		@ExcessEmployeeShareRate,
		@old_GovernmentShareRate,
		@GovernmentShareRate,
		@old_EmployeesCompensationShare,
		@EmployeesCompensationShare,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_GSIS_xpoView_update]
			@XpoIdentityColumn,
			@old_BaseSalary,
			@BaseSalary,
			@old_MaximumSalary,
			@MaximumSalary,
			@old_BaseEmployeeShareRate,
			@BaseEmployeeShareRate,
			@old_ExcessEmployeeShareRate,
			@ExcessEmployeeShareRate,
			@old_GovernmentShareRate,
			@GovernmentShareRate,
			@old_EmployeesCompensationShare,
			@EmployeesCompensationShare,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@old_BaseSalary,
			@BaseSalary,
			@old_MaximumSalary,
			@MaximumSalary,
			@old_BaseEmployeeShareRate,
			@BaseEmployeeShareRate,
			@old_ExcessEmployeeShareRate,
			@ExcessEmployeeShareRate,
			@old_GovernmentShareRate,
			@GovernmentShareRate,
			@old_EmployeesCompensationShare,
			@EmployeesCompensationShare,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_GSIS_xpoView_delete]
ON [GSIS_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[XpoIdentityColumn],
			[BaseSalary],
			[MaximumSalary],
			[BaseEmployeeShareRate],
			[ExcessEmployeeShareRate],
			[GovernmentShareRate],
			[EmployeesCompensationShare],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @BaseSalary money
	DECLARE @MaximumSalary money
	DECLARE @BaseEmployeeShareRate double precision
	DECLARE @ExcessEmployeeShareRate double precision
	DECLARE @GovernmentShareRate double precision
	DECLARE @EmployeesCompensationShare money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@BaseSalary,
		@MaximumSalary,
		@BaseEmployeeShareRate,
		@ExcessEmployeeShareRate,
		@GovernmentShareRate,
		@EmployeesCompensationShare,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_GSIS_xpoView_delete]
			@XpoIdentityColumn,
			@BaseSalary,
			@MaximumSalary,
			@BaseEmployeeShareRate,
			@ExcessEmployeeShareRate,
			@GovernmentShareRate,
			@EmployeesCompensationShare,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@BaseSalary,
			@MaximumSalary,
			@BaseEmployeeShareRate,
			@ExcessEmployeeShareRate,
			@GovernmentShareRate,
			@EmployeesCompensationShare,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [HDMF_xpoView] AS
	SELECT
		[Record_ID] AS XpoIdentityColumn,
		[MinimumSalary],
		[MaximumSalary],
		[EmployerPercentage],
		[EmployeePercentage],
		[OptimisticLockField],
		[GCRecord]
	FROM [HDMF]
GO
CREATE PROCEDURE [sp_HDMF_xpoView_insert]
	@XpoIdentityColumn int OUT,
	@MinimumSalary money,
	@MaximumSalary money,
	@EmployerPercentage double precision,
	@EmployeePercentage double precision,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [HDMF](
			[MinimumSalary],
			[MaximumSalary],
			[EmployerPercentage],
			[EmployeePercentage],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@MinimumSalary,
			@MaximumSalary,
			@EmployerPercentage,
			@EmployeePercentage,
			@OptimisticLockField,
			@GCRecord
		);
		SET @XpoIdentityColumn = SCOPE_IDENTITY();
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
CREATE PROCEDURE [sp_HDMF_xpoView_update]
	@Record_ID int,
	@old_MinimumSalary money,
	@MinimumSalary money,
	@old_MaximumSalary money,
	@MaximumSalary money,
	@old_EmployerPercentage double precision,
	@EmployerPercentage double precision,
	@old_EmployeePercentage double precision,
	@EmployeePercentage double precision,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [HDMF] SET
		[MinimumSalary]=@MinimumSalary,
		[MaximumSalary]=@MaximumSalary,
		[EmployerPercentage]=@EmployerPercentage,
		[EmployeePercentage]=@EmployeePercentage,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[Record_ID] = @Record_ID
GO
CREATE PROCEDURE [sp_HDMF_xpoView_delete]
	@Record_ID int,
	@old_MinimumSalary money,
	@old_MaximumSalary money,
	@old_EmployerPercentage double precision,
	@old_EmployeePercentage double precision,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [HDMF] WHERE
		[Record_ID] = @Record_ID
GO
CREATE TRIGGER [t_HDMF_xpoView_insert]
ON [HDMF_xpoView]
INSTEAD OF INSERT AS
BEGIN
	RAISERROR('Use sp_HDMF_xpoView_insert instead', 16, 1, null);
END
GO
CREATE TRIGGER [t_HDMF_xpoView_update]
ON [HDMF_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[XpoIdentityColumn],
			d.[MinimumSalary] as [old_MinimumSalary],
			i.[MinimumSalary],
			d.[MaximumSalary] as [old_MaximumSalary],
			i.[MaximumSalary],
			d.[EmployerPercentage] as [old_EmployerPercentage],
			i.[EmployerPercentage],
			d.[EmployeePercentage] as [old_EmployeePercentage],
			i.[EmployeePercentage],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[XpoIdentityColumn] = d.[XpoIdentityColumn]
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @old_MinimumSalary money
	DECLARE @MinimumSalary money
	DECLARE @old_MaximumSalary money
	DECLARE @MaximumSalary money
	DECLARE @old_EmployerPercentage double precision
	DECLARE @EmployerPercentage double precision
	DECLARE @old_EmployeePercentage double precision
	DECLARE @EmployeePercentage double precision
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@old_MinimumSalary,
		@MinimumSalary,
		@old_MaximumSalary,
		@MaximumSalary,
		@old_EmployerPercentage,
		@EmployerPercentage,
		@old_EmployeePercentage,
		@EmployeePercentage,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_HDMF_xpoView_update]
			@XpoIdentityColumn,
			@old_MinimumSalary,
			@MinimumSalary,
			@old_MaximumSalary,
			@MaximumSalary,
			@old_EmployerPercentage,
			@EmployerPercentage,
			@old_EmployeePercentage,
			@EmployeePercentage,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@old_MinimumSalary,
			@MinimumSalary,
			@old_MaximumSalary,
			@MaximumSalary,
			@old_EmployerPercentage,
			@EmployerPercentage,
			@old_EmployeePercentage,
			@EmployeePercentage,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_HDMF_xpoView_delete]
ON [HDMF_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[XpoIdentityColumn],
			[MinimumSalary],
			[MaximumSalary],
			[EmployerPercentage],
			[EmployeePercentage],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @MinimumSalary money
	DECLARE @MaximumSalary money
	DECLARE @EmployerPercentage double precision
	DECLARE @EmployeePercentage double precision
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@MinimumSalary,
		@MaximumSalary,
		@EmployerPercentage,
		@EmployeePercentage,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_HDMF_xpoView_delete]
			@XpoIdentityColumn,
			@MinimumSalary,
			@MaximumSalary,
			@EmployerPercentage,
			@EmployeePercentage,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@MinimumSalary,
			@MaximumSalary,
			@EmployerPercentage,
			@EmployeePercentage,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [HealthCareTaxExemption_xpoView] AS
	SELECT
		[RecordId] AS XpoIdentityColumn,
		[Employee_Id],
		[AmountExempted],
		[OptimisticLockField],
		[GCRecord]
	FROM [HealthCareTaxExemption]
GO
CREATE PROCEDURE [sp_HealthCareTaxExemption_xpoView_insert]
	@XpoIdentityColumn int OUT,
	@Employee_Id int,
	@AmountExempted money,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [HealthCareTaxExemption](
			[Employee_Id],
			[AmountExempted],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@Employee_Id,
			@AmountExempted,
			@OptimisticLockField,
			@GCRecord
		);
		SET @XpoIdentityColumn = SCOPE_IDENTITY();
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
CREATE PROCEDURE [sp_HealthCareTaxExemption_xpoView_update]
	@RecordId int,
	@old_Employee_Id int,
	@Employee_Id int,
	@old_AmountExempted money,
	@AmountExempted money,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [HealthCareTaxExemption] SET
		[Employee_Id]=@Employee_Id,
		[AmountExempted]=@AmountExempted,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[RecordId] = @RecordId
GO
CREATE PROCEDURE [sp_HealthCareTaxExemption_xpoView_delete]
	@RecordId int,
	@old_Employee_Id int,
	@old_AmountExempted money,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [HealthCareTaxExemption] WHERE
		[RecordId] = @RecordId
GO
CREATE TRIGGER [t_HealthCareTaxExemption_xpoView_insert]
ON [HealthCareTaxExemption_xpoView]
INSTEAD OF INSERT AS
BEGIN
	RAISERROR('Use sp_HealthCareTaxExemption_xpoView_insert instead', 16, 1, null);
END
GO
CREATE TRIGGER [t_HealthCareTaxExemption_xpoView_update]
ON [HealthCareTaxExemption_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[XpoIdentityColumn],
			d.[Employee_Id] as [old_Employee_Id],
			i.[Employee_Id],
			d.[AmountExempted] as [old_AmountExempted],
			i.[AmountExempted],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[XpoIdentityColumn] = d.[XpoIdentityColumn]
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @old_Employee_Id int
	DECLARE @Employee_Id int
	DECLARE @old_AmountExempted money
	DECLARE @AmountExempted money
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@old_Employee_Id,
		@Employee_Id,
		@old_AmountExempted,
		@AmountExempted,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_HealthCareTaxExemption_xpoView_update]
			@XpoIdentityColumn,
			@old_Employee_Id,
			@Employee_Id,
			@old_AmountExempted,
			@AmountExempted,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@old_Employee_Id,
			@Employee_Id,
			@old_AmountExempted,
			@AmountExempted,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_HealthCareTaxExemption_xpoView_delete]
ON [HealthCareTaxExemption_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[XpoIdentityColumn],
			[Employee_Id],
			[AmountExempted],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @Employee_Id int
	DECLARE @AmountExempted money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@Employee_Id,
		@AmountExempted,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_HealthCareTaxExemption_xpoView_delete]
			@XpoIdentityColumn,
			@Employee_Id,
			@AmountExempted,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@Employee_Id,
			@AmountExempted,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [Income_xpoView] AS
	SELECT
		[Employee_Id],
		[Income_Id],
		[Record_Id],
		[Amount],
		[IsSuspended],
		[Payroll_Id],
		[Is1stHalfDeduction],
		[Is2ndHalfDeduction],
		[OptimisticLockField],
		[GCRecord]
	FROM [Income]
GO
CREATE PROCEDURE [sp_Income_xpoView_insert]
	@Employee_Id int,
	@Income_Id nvarchar(40),
	@Record_Id int,
	@Amount money,
	@IsSuspended bit,
	@Payroll_Id int,
	@Is1stHalfDeduction bit,
	@Is2ndHalfDeduction bit,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [Income](
			[Employee_Id],
			[Income_Id],
			[Record_Id],
			[Amount],
			[IsSuspended],
			[Payroll_Id],
			[Is1stHalfDeduction],
			[Is2ndHalfDeduction],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@Employee_Id,
			@Income_Id,
			@Record_Id,
			@Amount,
			@IsSuspended,
			@Payroll_Id,
			@Is1stHalfDeduction,
			@Is2ndHalfDeduction,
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
CREATE PROCEDURE [sp_Income_xpoView_update]
	@Employee_Id int,
	@Income_Id nvarchar(40),
	@old_Record_Id int,
	@Record_Id int,
	@old_Amount money,
	@Amount money,
	@old_IsSuspended bit,
	@IsSuspended bit,
	@old_Payroll_Id int,
	@Payroll_Id int,
	@old_Is1stHalfDeduction bit,
	@Is1stHalfDeduction bit,
	@old_Is2ndHalfDeduction bit,
	@Is2ndHalfDeduction bit,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [Income] SET
		[Record_Id]=@Record_Id,
		[Amount]=@Amount,
		[IsSuspended]=@IsSuspended,
		[Payroll_Id]=@Payroll_Id,
		[Is1stHalfDeduction]=@Is1stHalfDeduction,
		[Is2ndHalfDeduction]=@Is2ndHalfDeduction,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[Employee_Id] = @Employee_Id AND
		[Income_Id] = @Income_Id
GO
CREATE PROCEDURE [sp_Income_xpoView_delete]
	@Employee_Id int,
	@Income_Id nvarchar(40),
	@old_Record_Id int,
	@old_Amount money,
	@old_IsSuspended bit,
	@old_Payroll_Id int,
	@old_Is1stHalfDeduction bit,
	@old_Is2ndHalfDeduction bit,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [Income] WHERE
		[Employee_Id] = @Employee_Id AND
		[Income_Id] = @Income_Id
GO
CREATE TRIGGER [t_Income_xpoView_insert]
ON [Income_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[Employee_Id],
			[Income_Id],
			[Record_Id],
			[Amount],
			[IsSuspended],
			[Payroll_Id],
			[Is1stHalfDeduction],
			[Is2ndHalfDeduction],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @Employee_Id int
	DECLARE @Income_Id nvarchar(40)
	DECLARE @Record_Id int
	DECLARE @Amount money
	DECLARE @IsSuspended bit
	DECLARE @Payroll_Id int
	DECLARE @Is1stHalfDeduction bit
	DECLARE @Is2ndHalfDeduction bit
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Employee_Id,
		@Income_Id,
		@Record_Id,
		@Amount,
		@IsSuspended,
		@Payroll_Id,
		@Is1stHalfDeduction,
		@Is2ndHalfDeduction,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Income_xpoView_insert]
			@Employee_Id,
			@Income_Id,
			@Record_Id,
			@Amount,
			@IsSuspended,
			@Payroll_Id,
			@Is1stHalfDeduction,
			@Is2ndHalfDeduction,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Employee_Id,
			@Income_Id,
			@Record_Id,
			@Amount,
			@IsSuspended,
			@Payroll_Id,
			@Is1stHalfDeduction,
			@Is2ndHalfDeduction,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_Income_xpoView_update]
ON [Income_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[Employee_Id],
			i.[Income_Id],
			d.[Record_Id] as [old_Record_Id],
			i.[Record_Id],
			d.[Amount] as [old_Amount],
			i.[Amount],
			d.[IsSuspended] as [old_IsSuspended],
			i.[IsSuspended],
			d.[Payroll_Id] as [old_Payroll_Id],
			i.[Payroll_Id],
			d.[Is1stHalfDeduction] as [old_Is1stHalfDeduction],
			i.[Is1stHalfDeduction],
			d.[Is2ndHalfDeduction] as [old_Is2ndHalfDeduction],
			i.[Is2ndHalfDeduction],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[Employee_Id] = d.[Employee_Id] AND
				i.[Income_Id] = d.[Income_Id]
	OPEN @cur
	DECLARE @Employee_Id int
	DECLARE @Income_Id nvarchar(40)
	DECLARE @old_Record_Id int
	DECLARE @Record_Id int
	DECLARE @old_Amount money
	DECLARE @Amount money
	DECLARE @old_IsSuspended bit
	DECLARE @IsSuspended bit
	DECLARE @old_Payroll_Id int
	DECLARE @Payroll_Id int
	DECLARE @old_Is1stHalfDeduction bit
	DECLARE @Is1stHalfDeduction bit
	DECLARE @old_Is2ndHalfDeduction bit
	DECLARE @Is2ndHalfDeduction bit
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Employee_Id,
		@Income_Id,
		@old_Record_Id,
		@Record_Id,
		@old_Amount,
		@Amount,
		@old_IsSuspended,
		@IsSuspended,
		@old_Payroll_Id,
		@Payroll_Id,
		@old_Is1stHalfDeduction,
		@Is1stHalfDeduction,
		@old_Is2ndHalfDeduction,
		@Is2ndHalfDeduction,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Income_xpoView_update]
			@Employee_Id,
			@Income_Id,
			@old_Record_Id,
			@Record_Id,
			@old_Amount,
			@Amount,
			@old_IsSuspended,
			@IsSuspended,
			@old_Payroll_Id,
			@Payroll_Id,
			@old_Is1stHalfDeduction,
			@Is1stHalfDeduction,
			@old_Is2ndHalfDeduction,
			@Is2ndHalfDeduction,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Employee_Id,
			@Income_Id,
			@old_Record_Id,
			@Record_Id,
			@old_Amount,
			@Amount,
			@old_IsSuspended,
			@IsSuspended,
			@old_Payroll_Id,
			@Payroll_Id,
			@old_Is1stHalfDeduction,
			@Is1stHalfDeduction,
			@old_Is2ndHalfDeduction,
			@Is2ndHalfDeduction,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_Income_xpoView_delete]
ON [Income_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[Employee_Id],
			[Income_Id],
			[Record_Id],
			[Amount],
			[IsSuspended],
			[Payroll_Id],
			[Is1stHalfDeduction],
			[Is2ndHalfDeduction],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @Employee_Id int
	DECLARE @Income_Id nvarchar(40)
	DECLARE @Record_Id int
	DECLARE @Amount money
	DECLARE @IsSuspended bit
	DECLARE @Payroll_Id int
	DECLARE @Is1stHalfDeduction bit
	DECLARE @Is2ndHalfDeduction bit
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Employee_Id,
		@Income_Id,
		@Record_Id,
		@Amount,
		@IsSuspended,
		@Payroll_Id,
		@Is1stHalfDeduction,
		@Is2ndHalfDeduction,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Income_xpoView_delete]
			@Employee_Id,
			@Income_Id,
			@Record_Id,
			@Amount,
			@IsSuspended,
			@Payroll_Id,
			@Is1stHalfDeduction,
			@Is2ndHalfDeduction,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Employee_Id,
			@Income_Id,
			@Record_Id,
			@Amount,
			@IsSuspended,
			@Payroll_Id,
			@Is1stHalfDeduction,
			@Is2ndHalfDeduction,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [IncomeCategory_xpoView] AS
	SELECT
		[Category],
		[Description],
		[SortOrder],
		[OptimisticLockField],
		[GCRecord]
	FROM [IncomeCategory]
GO
CREATE PROCEDURE [sp_IncomeCategory_xpoView_insert]
	@Category nvarchar(15),
	@Description nvarchar(50),
	@SortOrder smallint,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [IncomeCategory](
			[Category],
			[Description],
			[SortOrder],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@Category,
			@Description,
			@SortOrder,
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
CREATE PROCEDURE [sp_IncomeCategory_xpoView_update]
	@Category nvarchar(15),
	@old_Description nvarchar(50),
	@Description nvarchar(50),
	@old_SortOrder smallint,
	@SortOrder smallint,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [IncomeCategory] SET
		[Description]=@Description,
		[SortOrder]=@SortOrder,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[Category] = @Category
GO
CREATE PROCEDURE [sp_IncomeCategory_xpoView_delete]
	@Category nvarchar(15),
	@old_Description nvarchar(50),
	@old_SortOrder smallint,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [IncomeCategory] WHERE
		[Category] = @Category
GO
CREATE TRIGGER [t_IncomeCategory_xpoView_insert]
ON [IncomeCategory_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[Category],
			[Description],
			[SortOrder],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @Category nvarchar(15)
	DECLARE @Description nvarchar(50)
	DECLARE @SortOrder smallint
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Category,
		@Description,
		@SortOrder,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_IncomeCategory_xpoView_insert]
			@Category,
			@Description,
			@SortOrder,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Category,
			@Description,
			@SortOrder,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_IncomeCategory_xpoView_update]
ON [IncomeCategory_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[Category],
			d.[Description] as [old_Description],
			i.[Description],
			d.[SortOrder] as [old_SortOrder],
			i.[SortOrder],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[Category] = d.[Category]
	OPEN @cur
	DECLARE @Category nvarchar(15)
	DECLARE @old_Description nvarchar(50)
	DECLARE @Description nvarchar(50)
	DECLARE @old_SortOrder smallint
	DECLARE @SortOrder smallint
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Category,
		@old_Description,
		@Description,
		@old_SortOrder,
		@SortOrder,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_IncomeCategory_xpoView_update]
			@Category,
			@old_Description,
			@Description,
			@old_SortOrder,
			@SortOrder,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Category,
			@old_Description,
			@Description,
			@old_SortOrder,
			@SortOrder,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_IncomeCategory_xpoView_delete]
ON [IncomeCategory_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[Category],
			[Description],
			[SortOrder],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @Category nvarchar(15)
	DECLARE @Description nvarchar(50)
	DECLARE @SortOrder smallint
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Category,
		@Description,
		@SortOrder,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_IncomeCategory_xpoView_delete]
			@Category,
			@Description,
			@SortOrder,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Category,
			@Description,
			@SortOrder,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [IncomeJournal_xpoView] AS
	SELECT
		[IJournal_Id] AS XpoIdentityColumn,
		[PJournal_Id],
		[Employee_Id],
		[Payroll_Id],
		[Income_Id],
		[Amount],
		[OptimisticLockField],
		[GCRecord]
	FROM [IncomeJournal]
GO
CREATE PROCEDURE [sp_IncomeJournal_xpoView_insert]
	@XpoIdentityColumn int OUT,
	@PJournal_Id int,
	@Employee_Id int,
	@Payroll_Id int,
	@Income_Id nvarchar(40),
	@Amount money,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [IncomeJournal](
			[PJournal_Id],
			[Employee_Id],
			[Payroll_Id],
			[Income_Id],
			[Amount],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@PJournal_Id,
			@Employee_Id,
			@Payroll_Id,
			@Income_Id,
			@Amount,
			@OptimisticLockField,
			@GCRecord
		);
		SET @XpoIdentityColumn = SCOPE_IDENTITY();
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
CREATE PROCEDURE [sp_IncomeJournal_xpoView_update]
	@IJournal_Id int,
	@old_PJournal_Id int,
	@PJournal_Id int,
	@old_Employee_Id int,
	@Employee_Id int,
	@old_Payroll_Id int,
	@Payroll_Id int,
	@old_Income_Id nvarchar(40),
	@Income_Id nvarchar(40),
	@old_Amount money,
	@Amount money,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [IncomeJournal] SET
		[PJournal_Id]=@PJournal_Id,
		[Employee_Id]=@Employee_Id,
		[Payroll_Id]=@Payroll_Id,
		[Income_Id]=@Income_Id,
		[Amount]=@Amount,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[IJournal_Id] = @IJournal_Id
GO
CREATE PROCEDURE [sp_IncomeJournal_xpoView_delete]
	@IJournal_Id int,
	@old_PJournal_Id int,
	@old_Employee_Id int,
	@old_Payroll_Id int,
	@old_Income_Id nvarchar(40),
	@old_Amount money,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [IncomeJournal] WHERE
		[IJournal_Id] = @IJournal_Id
GO
CREATE TRIGGER [t_IncomeJournal_xpoView_insert]
ON [IncomeJournal_xpoView]
INSTEAD OF INSERT AS
BEGIN
	RAISERROR('Use sp_IncomeJournal_xpoView_insert instead', 16, 1, null);
END
GO
CREATE TRIGGER [t_IncomeJournal_xpoView_update]
ON [IncomeJournal_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[XpoIdentityColumn],
			d.[PJournal_Id] as [old_PJournal_Id],
			i.[PJournal_Id],
			d.[Employee_Id] as [old_Employee_Id],
			i.[Employee_Id],
			d.[Payroll_Id] as [old_Payroll_Id],
			i.[Payroll_Id],
			d.[Income_Id] as [old_Income_Id],
			i.[Income_Id],
			d.[Amount] as [old_Amount],
			i.[Amount],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[XpoIdentityColumn] = d.[XpoIdentityColumn]
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @old_PJournal_Id int
	DECLARE @PJournal_Id int
	DECLARE @old_Employee_Id int
	DECLARE @Employee_Id int
	DECLARE @old_Payroll_Id int
	DECLARE @Payroll_Id int
	DECLARE @old_Income_Id nvarchar(40)
	DECLARE @Income_Id nvarchar(40)
	DECLARE @old_Amount money
	DECLARE @Amount money
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@old_PJournal_Id,
		@PJournal_Id,
		@old_Employee_Id,
		@Employee_Id,
		@old_Payroll_Id,
		@Payroll_Id,
		@old_Income_Id,
		@Income_Id,
		@old_Amount,
		@Amount,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_IncomeJournal_xpoView_update]
			@XpoIdentityColumn,
			@old_PJournal_Id,
			@PJournal_Id,
			@old_Employee_Id,
			@Employee_Id,
			@old_Payroll_Id,
			@Payroll_Id,
			@old_Income_Id,
			@Income_Id,
			@old_Amount,
			@Amount,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@old_PJournal_Id,
			@PJournal_Id,
			@old_Employee_Id,
			@Employee_Id,
			@old_Payroll_Id,
			@Payroll_Id,
			@old_Income_Id,
			@Income_Id,
			@old_Amount,
			@Amount,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_IncomeJournal_xpoView_delete]
ON [IncomeJournal_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[XpoIdentityColumn],
			[PJournal_Id],
			[Employee_Id],
			[Payroll_Id],
			[Income_Id],
			[Amount],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @PJournal_Id int
	DECLARE @Employee_Id int
	DECLARE @Payroll_Id int
	DECLARE @Income_Id nvarchar(40)
	DECLARE @Amount money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@PJournal_Id,
		@Employee_Id,
		@Payroll_Id,
		@Income_Id,
		@Amount,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_IncomeJournal_xpoView_delete]
			@XpoIdentityColumn,
			@PJournal_Id,
			@Employee_Id,
			@Payroll_Id,
			@Income_Id,
			@Amount,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@PJournal_Id,
			@Employee_Id,
			@Payroll_Id,
			@Income_Id,
			@Amount,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [IncomeSetup_xpoView] AS
	SELECT
		[Income_Id],
		[Description],
		[Shortname],
		[SortOrder],
		[IsActive],
		[IsTaxable],
		[PayType],
		[Formula],
		[Category],
		[AccountId],
		[ActiveFlag],
		[TaxableFlag],
		[AccountCode],
		[RptColumnName],
		[IsLWOPDeductible],
		[IsManhoursIncome],
		[Is1stHalfOnly],
		[Is2ndHalfOnly],
		[RptColumn],
		[OptimisticLockField],
		[GCRecord]
	FROM [IncomeSetup]
GO
CREATE PROCEDURE [sp_IncomeSetup_xpoView_insert]
	@Income_Id nvarchar(40),
	@Description nvarchar(50),
	@Shortname nvarchar(20),
	@SortOrder smallint,
	@IsActive tinyint,
	@IsTaxable bit,
	@PayType nvarchar(10),
	@Formula nvarchar(50),
	@Category nvarchar(15) = null,
	@AccountId int,
	@ActiveFlag tinyint,
	@TaxableFlag bit,
	@AccountCode nvarchar(10),
	@RptColumnName nvarchar(50),
	@IsLWOPDeductible bit,
	@IsManhoursIncome bit,
	@Is1stHalfOnly bit,
	@Is2ndHalfOnly bit,
	@RptColumn nvarchar(50),
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [IncomeSetup](
			[Income_Id],
			[Description],
			[Shortname],
			[SortOrder],
			[IsActive],
			[IsTaxable],
			[PayType],
			[Formula],
			[Category],
			[AccountId],
			[ActiveFlag],
			[TaxableFlag],
			[AccountCode],
			[RptColumnName],
			[IsLWOPDeductible],
			[IsManhoursIncome],
			[Is1stHalfOnly],
			[Is2ndHalfOnly],
			[RptColumn],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@Income_Id,
			@Description,
			@Shortname,
			@SortOrder,
			@IsActive,
			@IsTaxable,
			@PayType,
			@Formula,
			@Category,
			@AccountId,
			@ActiveFlag,
			@TaxableFlag,
			@AccountCode,
			@RptColumnName,
			@IsLWOPDeductible,
			@IsManhoursIncome,
			@Is1stHalfOnly,
			@Is2ndHalfOnly,
			@RptColumn,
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
CREATE PROCEDURE [sp_IncomeSetup_xpoView_update]
	@Income_Id nvarchar(40),
	@old_Description nvarchar(50),
	@Description nvarchar(50),
	@old_Shortname nvarchar(20),
	@Shortname nvarchar(20),
	@old_SortOrder smallint,
	@SortOrder smallint,
	@old_IsActive tinyint,
	@IsActive tinyint,
	@old_IsTaxable bit,
	@IsTaxable bit,
	@old_PayType nvarchar(10),
	@PayType nvarchar(10),
	@old_Formula nvarchar(50),
	@Formula nvarchar(50),
	@old_Category nvarchar(15),
	@Category nvarchar(15),
	@old_AccountId int,
	@AccountId int,
	@old_ActiveFlag tinyint,
	@ActiveFlag tinyint,
	@old_TaxableFlag bit,
	@TaxableFlag bit,
	@old_AccountCode nvarchar(10),
	@AccountCode nvarchar(10),
	@old_RptColumnName nvarchar(50),
	@RptColumnName nvarchar(50),
	@old_IsLWOPDeductible bit,
	@IsLWOPDeductible bit,
	@old_IsManhoursIncome bit,
	@IsManhoursIncome bit,
	@old_Is1stHalfOnly bit,
	@Is1stHalfOnly bit,
	@old_Is2ndHalfOnly bit,
	@Is2ndHalfOnly bit,
	@old_RptColumn nvarchar(50),
	@RptColumn nvarchar(50),
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [IncomeSetup] SET
		[Description]=@Description,
		[Shortname]=@Shortname,
		[SortOrder]=@SortOrder,
		[IsActive]=@IsActive,
		[IsTaxable]=@IsTaxable,
		[PayType]=@PayType,
		[Formula]=@Formula,
		[Category]=@Category,
		[AccountId]=@AccountId,
		[ActiveFlag]=@ActiveFlag,
		[TaxableFlag]=@TaxableFlag,
		[AccountCode]=@AccountCode,
		[RptColumnName]=@RptColumnName,
		[IsLWOPDeductible]=@IsLWOPDeductible,
		[IsManhoursIncome]=@IsManhoursIncome,
		[Is1stHalfOnly]=@Is1stHalfOnly,
		[Is2ndHalfOnly]=@Is2ndHalfOnly,
		[RptColumn]=@RptColumn,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[Income_Id] = @Income_Id
GO
CREATE PROCEDURE [sp_IncomeSetup_xpoView_delete]
	@Income_Id nvarchar(40),
	@old_Description nvarchar(50),
	@old_Shortname nvarchar(20),
	@old_SortOrder smallint,
	@old_IsActive tinyint,
	@old_IsTaxable bit,
	@old_PayType nvarchar(10),
	@old_Formula nvarchar(50),
	@old_Category nvarchar(15),
	@old_AccountId int,
	@old_ActiveFlag tinyint,
	@old_TaxableFlag bit,
	@old_AccountCode nvarchar(10),
	@old_RptColumnName nvarchar(50),
	@old_IsLWOPDeductible bit,
	@old_IsManhoursIncome bit,
	@old_Is1stHalfOnly bit,
	@old_Is2ndHalfOnly bit,
	@old_RptColumn nvarchar(50),
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [IncomeSetup] WHERE
		[Income_Id] = @Income_Id
GO
CREATE TRIGGER [t_IncomeSetup_xpoView_insert]
ON [IncomeSetup_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[Income_Id],
			[Description],
			[Shortname],
			[SortOrder],
			[IsActive],
			[IsTaxable],
			[PayType],
			[Formula],
			[Category],
			[AccountId],
			[ActiveFlag],
			[TaxableFlag],
			[AccountCode],
			[RptColumnName],
			[IsLWOPDeductible],
			[IsManhoursIncome],
			[Is1stHalfOnly],
			[Is2ndHalfOnly],
			[RptColumn],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @Income_Id nvarchar(40)
	DECLARE @Description nvarchar(50)
	DECLARE @Shortname nvarchar(20)
	DECLARE @SortOrder smallint
	DECLARE @IsActive tinyint
	DECLARE @IsTaxable bit
	DECLARE @PayType nvarchar(10)
	DECLARE @Formula nvarchar(50)
	DECLARE @Category nvarchar(15)
	DECLARE @AccountId int
	DECLARE @ActiveFlag tinyint
	DECLARE @TaxableFlag bit
	DECLARE @AccountCode nvarchar(10)
	DECLARE @RptColumnName nvarchar(50)
	DECLARE @IsLWOPDeductible bit
	DECLARE @IsManhoursIncome bit
	DECLARE @Is1stHalfOnly bit
	DECLARE @Is2ndHalfOnly bit
	DECLARE @RptColumn nvarchar(50)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Income_Id,
		@Description,
		@Shortname,
		@SortOrder,
		@IsActive,
		@IsTaxable,
		@PayType,
		@Formula,
		@Category,
		@AccountId,
		@ActiveFlag,
		@TaxableFlag,
		@AccountCode,
		@RptColumnName,
		@IsLWOPDeductible,
		@IsManhoursIncome,
		@Is1stHalfOnly,
		@Is2ndHalfOnly,
		@RptColumn,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_IncomeSetup_xpoView_insert]
			@Income_Id,
			@Description,
			@Shortname,
			@SortOrder,
			@IsActive,
			@IsTaxable,
			@PayType,
			@Formula,
			@Category,
			@AccountId,
			@ActiveFlag,
			@TaxableFlag,
			@AccountCode,
			@RptColumnName,
			@IsLWOPDeductible,
			@IsManhoursIncome,
			@Is1stHalfOnly,
			@Is2ndHalfOnly,
			@RptColumn,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Income_Id,
			@Description,
			@Shortname,
			@SortOrder,
			@IsActive,
			@IsTaxable,
			@PayType,
			@Formula,
			@Category,
			@AccountId,
			@ActiveFlag,
			@TaxableFlag,
			@AccountCode,
			@RptColumnName,
			@IsLWOPDeductible,
			@IsManhoursIncome,
			@Is1stHalfOnly,
			@Is2ndHalfOnly,
			@RptColumn,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_IncomeSetup_xpoView_update]
ON [IncomeSetup_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[Income_Id],
			d.[Description] as [old_Description],
			i.[Description],
			d.[Shortname] as [old_Shortname],
			i.[Shortname],
			d.[SortOrder] as [old_SortOrder],
			i.[SortOrder],
			d.[IsActive] as [old_IsActive],
			i.[IsActive],
			d.[IsTaxable] as [old_IsTaxable],
			i.[IsTaxable],
			d.[PayType] as [old_PayType],
			i.[PayType],
			d.[Formula] as [old_Formula],
			i.[Formula],
			d.[Category] as [old_Category],
			i.[Category],
			d.[AccountId] as [old_AccountId],
			i.[AccountId],
			d.[ActiveFlag] as [old_ActiveFlag],
			i.[ActiveFlag],
			d.[TaxableFlag] as [old_TaxableFlag],
			i.[TaxableFlag],
			d.[AccountCode] as [old_AccountCode],
			i.[AccountCode],
			d.[RptColumnName] as [old_RptColumnName],
			i.[RptColumnName],
			d.[IsLWOPDeductible] as [old_IsLWOPDeductible],
			i.[IsLWOPDeductible],
			d.[IsManhoursIncome] as [old_IsManhoursIncome],
			i.[IsManhoursIncome],
			d.[Is1stHalfOnly] as [old_Is1stHalfOnly],
			i.[Is1stHalfOnly],
			d.[Is2ndHalfOnly] as [old_Is2ndHalfOnly],
			i.[Is2ndHalfOnly],
			d.[RptColumn] as [old_RptColumn],
			i.[RptColumn],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[Income_Id] = d.[Income_Id]
	OPEN @cur
	DECLARE @Income_Id nvarchar(40)
	DECLARE @old_Description nvarchar(50)
	DECLARE @Description nvarchar(50)
	DECLARE @old_Shortname nvarchar(20)
	DECLARE @Shortname nvarchar(20)
	DECLARE @old_SortOrder smallint
	DECLARE @SortOrder smallint
	DECLARE @old_IsActive tinyint
	DECLARE @IsActive tinyint
	DECLARE @old_IsTaxable bit
	DECLARE @IsTaxable bit
	DECLARE @old_PayType nvarchar(10)
	DECLARE @PayType nvarchar(10)
	DECLARE @old_Formula nvarchar(50)
	DECLARE @Formula nvarchar(50)
	DECLARE @old_Category nvarchar(15)
	DECLARE @Category nvarchar(15)
	DECLARE @old_AccountId int
	DECLARE @AccountId int
	DECLARE @old_ActiveFlag tinyint
	DECLARE @ActiveFlag tinyint
	DECLARE @old_TaxableFlag bit
	DECLARE @TaxableFlag bit
	DECLARE @old_AccountCode nvarchar(10)
	DECLARE @AccountCode nvarchar(10)
	DECLARE @old_RptColumnName nvarchar(50)
	DECLARE @RptColumnName nvarchar(50)
	DECLARE @old_IsLWOPDeductible bit
	DECLARE @IsLWOPDeductible bit
	DECLARE @old_IsManhoursIncome bit
	DECLARE @IsManhoursIncome bit
	DECLARE @old_Is1stHalfOnly bit
	DECLARE @Is1stHalfOnly bit
	DECLARE @old_Is2ndHalfOnly bit
	DECLARE @Is2ndHalfOnly bit
	DECLARE @old_RptColumn nvarchar(50)
	DECLARE @RptColumn nvarchar(50)
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Income_Id,
		@old_Description,
		@Description,
		@old_Shortname,
		@Shortname,
		@old_SortOrder,
		@SortOrder,
		@old_IsActive,
		@IsActive,
		@old_IsTaxable,
		@IsTaxable,
		@old_PayType,
		@PayType,
		@old_Formula,
		@Formula,
		@old_Category,
		@Category,
		@old_AccountId,
		@AccountId,
		@old_ActiveFlag,
		@ActiveFlag,
		@old_TaxableFlag,
		@TaxableFlag,
		@old_AccountCode,
		@AccountCode,
		@old_RptColumnName,
		@RptColumnName,
		@old_IsLWOPDeductible,
		@IsLWOPDeductible,
		@old_IsManhoursIncome,
		@IsManhoursIncome,
		@old_Is1stHalfOnly,
		@Is1stHalfOnly,
		@old_Is2ndHalfOnly,
		@Is2ndHalfOnly,
		@old_RptColumn,
		@RptColumn,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_IncomeSetup_xpoView_update]
			@Income_Id,
			@old_Description,
			@Description,
			@old_Shortname,
			@Shortname,
			@old_SortOrder,
			@SortOrder,
			@old_IsActive,
			@IsActive,
			@old_IsTaxable,
			@IsTaxable,
			@old_PayType,
			@PayType,
			@old_Formula,
			@Formula,
			@old_Category,
			@Category,
			@old_AccountId,
			@AccountId,
			@old_ActiveFlag,
			@ActiveFlag,
			@old_TaxableFlag,
			@TaxableFlag,
			@old_AccountCode,
			@AccountCode,
			@old_RptColumnName,
			@RptColumnName,
			@old_IsLWOPDeductible,
			@IsLWOPDeductible,
			@old_IsManhoursIncome,
			@IsManhoursIncome,
			@old_Is1stHalfOnly,
			@Is1stHalfOnly,
			@old_Is2ndHalfOnly,
			@Is2ndHalfOnly,
			@old_RptColumn,
			@RptColumn,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Income_Id,
			@old_Description,
			@Description,
			@old_Shortname,
			@Shortname,
			@old_SortOrder,
			@SortOrder,
			@old_IsActive,
			@IsActive,
			@old_IsTaxable,
			@IsTaxable,
			@old_PayType,
			@PayType,
			@old_Formula,
			@Formula,
			@old_Category,
			@Category,
			@old_AccountId,
			@AccountId,
			@old_ActiveFlag,
			@ActiveFlag,
			@old_TaxableFlag,
			@TaxableFlag,
			@old_AccountCode,
			@AccountCode,
			@old_RptColumnName,
			@RptColumnName,
			@old_IsLWOPDeductible,
			@IsLWOPDeductible,
			@old_IsManhoursIncome,
			@IsManhoursIncome,
			@old_Is1stHalfOnly,
			@Is1stHalfOnly,
			@old_Is2ndHalfOnly,
			@Is2ndHalfOnly,
			@old_RptColumn,
			@RptColumn,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_IncomeSetup_xpoView_delete]
ON [IncomeSetup_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[Income_Id],
			[Description],
			[Shortname],
			[SortOrder],
			[IsActive],
			[IsTaxable],
			[PayType],
			[Formula],
			[Category],
			[AccountId],
			[ActiveFlag],
			[TaxableFlag],
			[AccountCode],
			[RptColumnName],
			[IsLWOPDeductible],
			[IsManhoursIncome],
			[Is1stHalfOnly],
			[Is2ndHalfOnly],
			[RptColumn],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @Income_Id nvarchar(40)
	DECLARE @Description nvarchar(50)
	DECLARE @Shortname nvarchar(20)
	DECLARE @SortOrder smallint
	DECLARE @IsActive tinyint
	DECLARE @IsTaxable bit
	DECLARE @PayType nvarchar(10)
	DECLARE @Formula nvarchar(50)
	DECLARE @Category nvarchar(15)
	DECLARE @AccountId int
	DECLARE @ActiveFlag tinyint
	DECLARE @TaxableFlag bit
	DECLARE @AccountCode nvarchar(10)
	DECLARE @RptColumnName nvarchar(50)
	DECLARE @IsLWOPDeductible bit
	DECLARE @IsManhoursIncome bit
	DECLARE @Is1stHalfOnly bit
	DECLARE @Is2ndHalfOnly bit
	DECLARE @RptColumn nvarchar(50)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Income_Id,
		@Description,
		@Shortname,
		@SortOrder,
		@IsActive,
		@IsTaxable,
		@PayType,
		@Formula,
		@Category,
		@AccountId,
		@ActiveFlag,
		@TaxableFlag,
		@AccountCode,
		@RptColumnName,
		@IsLWOPDeductible,
		@IsManhoursIncome,
		@Is1stHalfOnly,
		@Is2ndHalfOnly,
		@RptColumn,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_IncomeSetup_xpoView_delete]
			@Income_Id,
			@Description,
			@Shortname,
			@SortOrder,
			@IsActive,
			@IsTaxable,
			@PayType,
			@Formula,
			@Category,
			@AccountId,
			@ActiveFlag,
			@TaxableFlag,
			@AccountCode,
			@RptColumnName,
			@IsLWOPDeductible,
			@IsManhoursIncome,
			@Is1stHalfOnly,
			@Is2ndHalfOnly,
			@RptColumn,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Income_Id,
			@Description,
			@Shortname,
			@SortOrder,
			@IsActive,
			@IsTaxable,
			@PayType,
			@Formula,
			@Category,
			@AccountId,
			@ActiveFlag,
			@TaxableFlag,
			@AccountCode,
			@RptColumnName,
			@IsLWOPDeductible,
			@IsManhoursIncome,
			@Is1stHalfOnly,
			@Is2ndHalfOnly,
			@RptColumn,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [ITWSetup_xpoView] AS
	SELECT
		[PayType],
		[TaxExemptionCode],
		[MinimumSalary],
		[MaximumSalary],
		[Record_Id],
		[InitialAmount],
		[BaseTaxAmount],
		[ExcessTaxPercentRate],
		[OptimisticLockField],
		[GCRecord]
	FROM [ITWSetup]
GO
CREATE PROCEDURE [sp_ITWSetup_xpoView_insert]
	@PayType nvarchar(15),
	@TaxExemptionCode nvarchar(15),
	@MinimumSalary money,
	@MaximumSalary money,
	@Record_Id int,
	@InitialAmount money,
	@BaseTaxAmount money,
	@ExcessTaxPercentRate money,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [ITWSetup](
			[PayType],
			[TaxExemptionCode],
			[MinimumSalary],
			[MaximumSalary],
			[Record_Id],
			[InitialAmount],
			[BaseTaxAmount],
			[ExcessTaxPercentRate],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@PayType,
			@TaxExemptionCode,
			@MinimumSalary,
			@MaximumSalary,
			@Record_Id,
			@InitialAmount,
			@BaseTaxAmount,
			@ExcessTaxPercentRate,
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
CREATE PROCEDURE [sp_ITWSetup_xpoView_update]
	@PayType nvarchar(15),
	@TaxExemptionCode nvarchar(15),
	@MinimumSalary money,
	@MaximumSalary money,
	@old_Record_Id int,
	@Record_Id int,
	@old_InitialAmount money,
	@InitialAmount money,
	@old_BaseTaxAmount money,
	@BaseTaxAmount money,
	@old_ExcessTaxPercentRate money,
	@ExcessTaxPercentRate money,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [ITWSetup] SET
		[Record_Id]=@Record_Id,
		[InitialAmount]=@InitialAmount,
		[BaseTaxAmount]=@BaseTaxAmount,
		[ExcessTaxPercentRate]=@ExcessTaxPercentRate,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[PayType] = @PayType AND
		[TaxExemptionCode] = @TaxExemptionCode AND
		[MinimumSalary] = @MinimumSalary AND
		[MaximumSalary] = @MaximumSalary
GO
CREATE PROCEDURE [sp_ITWSetup_xpoView_delete]
	@PayType nvarchar(15),
	@TaxExemptionCode nvarchar(15),
	@MinimumSalary money,
	@MaximumSalary money,
	@old_Record_Id int,
	@old_InitialAmount money,
	@old_BaseTaxAmount money,
	@old_ExcessTaxPercentRate money,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [ITWSetup] WHERE
		[PayType] = @PayType AND
		[TaxExemptionCode] = @TaxExemptionCode AND
		[MinimumSalary] = @MinimumSalary AND
		[MaximumSalary] = @MaximumSalary
GO
CREATE TRIGGER [t_ITWSetup_xpoView_insert]
ON [ITWSetup_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[PayType],
			[TaxExemptionCode],
			[MinimumSalary],
			[MaximumSalary],
			[Record_Id],
			[InitialAmount],
			[BaseTaxAmount],
			[ExcessTaxPercentRate],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @PayType nvarchar(15)
	DECLARE @TaxExemptionCode nvarchar(15)
	DECLARE @MinimumSalary money
	DECLARE @MaximumSalary money
	DECLARE @Record_Id int
	DECLARE @InitialAmount money
	DECLARE @BaseTaxAmount money
	DECLARE @ExcessTaxPercentRate money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@PayType,
		@TaxExemptionCode,
		@MinimumSalary,
		@MaximumSalary,
		@Record_Id,
		@InitialAmount,
		@BaseTaxAmount,
		@ExcessTaxPercentRate,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_ITWSetup_xpoView_insert]
			@PayType,
			@TaxExemptionCode,
			@MinimumSalary,
			@MaximumSalary,
			@Record_Id,
			@InitialAmount,
			@BaseTaxAmount,
			@ExcessTaxPercentRate,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@PayType,
			@TaxExemptionCode,
			@MinimumSalary,
			@MaximumSalary,
			@Record_Id,
			@InitialAmount,
			@BaseTaxAmount,
			@ExcessTaxPercentRate,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_ITWSetup_xpoView_update]
ON [ITWSetup_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[PayType],
			i.[TaxExemptionCode],
			i.[MinimumSalary],
			i.[MaximumSalary],
			d.[Record_Id] as [old_Record_Id],
			i.[Record_Id],
			d.[InitialAmount] as [old_InitialAmount],
			i.[InitialAmount],
			d.[BaseTaxAmount] as [old_BaseTaxAmount],
			i.[BaseTaxAmount],
			d.[ExcessTaxPercentRate] as [old_ExcessTaxPercentRate],
			i.[ExcessTaxPercentRate],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[PayType] = d.[PayType] AND
				i.[TaxExemptionCode] = d.[TaxExemptionCode] AND
				i.[MinimumSalary] = d.[MinimumSalary] AND
				i.[MaximumSalary] = d.[MaximumSalary]
	OPEN @cur
	DECLARE @PayType nvarchar(15)
	DECLARE @TaxExemptionCode nvarchar(15)
	DECLARE @MinimumSalary money
	DECLARE @MaximumSalary money
	DECLARE @old_Record_Id int
	DECLARE @Record_Id int
	DECLARE @old_InitialAmount money
	DECLARE @InitialAmount money
	DECLARE @old_BaseTaxAmount money
	DECLARE @BaseTaxAmount money
	DECLARE @old_ExcessTaxPercentRate money
	DECLARE @ExcessTaxPercentRate money
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@PayType,
		@TaxExemptionCode,
		@MinimumSalary,
		@MaximumSalary,
		@old_Record_Id,
		@Record_Id,
		@old_InitialAmount,
		@InitialAmount,
		@old_BaseTaxAmount,
		@BaseTaxAmount,
		@old_ExcessTaxPercentRate,
		@ExcessTaxPercentRate,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_ITWSetup_xpoView_update]
			@PayType,
			@TaxExemptionCode,
			@MinimumSalary,
			@MaximumSalary,
			@old_Record_Id,
			@Record_Id,
			@old_InitialAmount,
			@InitialAmount,
			@old_BaseTaxAmount,
			@BaseTaxAmount,
			@old_ExcessTaxPercentRate,
			@ExcessTaxPercentRate,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@PayType,
			@TaxExemptionCode,
			@MinimumSalary,
			@MaximumSalary,
			@old_Record_Id,
			@Record_Id,
			@old_InitialAmount,
			@InitialAmount,
			@old_BaseTaxAmount,
			@BaseTaxAmount,
			@old_ExcessTaxPercentRate,
			@ExcessTaxPercentRate,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_ITWSetup_xpoView_delete]
ON [ITWSetup_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[PayType],
			[TaxExemptionCode],
			[MinimumSalary],
			[MaximumSalary],
			[Record_Id],
			[InitialAmount],
			[BaseTaxAmount],
			[ExcessTaxPercentRate],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @PayType nvarchar(15)
	DECLARE @TaxExemptionCode nvarchar(15)
	DECLARE @MinimumSalary money
	DECLARE @MaximumSalary money
	DECLARE @Record_Id int
	DECLARE @InitialAmount money
	DECLARE @BaseTaxAmount money
	DECLARE @ExcessTaxPercentRate money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@PayType,
		@TaxExemptionCode,
		@MinimumSalary,
		@MaximumSalary,
		@Record_Id,
		@InitialAmount,
		@BaseTaxAmount,
		@ExcessTaxPercentRate,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_ITWSetup_xpoView_delete]
			@PayType,
			@TaxExemptionCode,
			@MinimumSalary,
			@MaximumSalary,
			@Record_Id,
			@InitialAmount,
			@BaseTaxAmount,
			@ExcessTaxPercentRate,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@PayType,
			@TaxExemptionCode,
			@MinimumSalary,
			@MaximumSalary,
			@Record_Id,
			@InitialAmount,
			@BaseTaxAmount,
			@ExcessTaxPercentRate,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [ManhourInput_xpoView] AS
	SELECT
		[Employee_Id],
		[Income_Id],
		[Payroll_Id],
		[Manhour_Id],
		[ManhourCode],
		[Hours],
		[Days],
		[DurationTicks],
		[OptimisticLockField],
		[GCRecord]
	FROM [ManhourInput]
GO
CREATE PROCEDURE [sp_ManhourInput_xpoView_insert]
	@Employee_Id int,
	@Income_Id nvarchar(40),
	@Payroll_Id int,
	@Manhour_Id int,
	@ManhourCode nvarchar(35),
	@Hours money,
	@Days money,
	@DurationTicks bigint,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [ManhourInput](
			[Employee_Id],
			[Income_Id],
			[Payroll_Id],
			[Manhour_Id],
			[ManhourCode],
			[Hours],
			[Days],
			[DurationTicks],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@Employee_Id,
			@Income_Id,
			@Payroll_Id,
			@Manhour_Id,
			@ManhourCode,
			@Hours,
			@Days,
			@DurationTicks,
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
CREATE PROCEDURE [sp_ManhourInput_xpoView_update]
	@Employee_Id int,
	@Income_Id nvarchar(40),
	@Payroll_Id int,
	@old_Manhour_Id int,
	@Manhour_Id int,
	@old_ManhourCode nvarchar(35),
	@ManhourCode nvarchar(35),
	@old_Hours money,
	@Hours money,
	@old_Days money,
	@Days money,
	@old_DurationTicks bigint,
	@DurationTicks bigint,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [ManhourInput] SET
		[Manhour_Id]=@Manhour_Id,
		[ManhourCode]=@ManhourCode,
		[Hours]=@Hours,
		[Days]=@Days,
		[DurationTicks]=@DurationTicks,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[Employee_Id] = @Employee_Id AND
		[Income_Id] = @Income_Id AND
		[Payroll_Id] = @Payroll_Id
GO
CREATE PROCEDURE [sp_ManhourInput_xpoView_delete]
	@Employee_Id int,
	@Income_Id nvarchar(40),
	@Payroll_Id int,
	@old_Manhour_Id int,
	@old_ManhourCode nvarchar(35),
	@old_Hours money,
	@old_Days money,
	@old_DurationTicks bigint,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [ManhourInput] WHERE
		[Employee_Id] = @Employee_Id AND
		[Income_Id] = @Income_Id AND
		[Payroll_Id] = @Payroll_Id
GO
CREATE TRIGGER [t_ManhourInput_xpoView_insert]
ON [ManhourInput_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[Employee_Id],
			[Income_Id],
			[Payroll_Id],
			[Manhour_Id],
			[ManhourCode],
			[Hours],
			[Days],
			[DurationTicks],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @Employee_Id int
	DECLARE @Income_Id nvarchar(40)
	DECLARE @Payroll_Id int
	DECLARE @Manhour_Id int
	DECLARE @ManhourCode nvarchar(35)
	DECLARE @Hours money
	DECLARE @Days money
	DECLARE @DurationTicks bigint
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Employee_Id,
		@Income_Id,
		@Payroll_Id,
		@Manhour_Id,
		@ManhourCode,
		@Hours,
		@Days,
		@DurationTicks,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_ManhourInput_xpoView_insert]
			@Employee_Id,
			@Income_Id,
			@Payroll_Id,
			@Manhour_Id,
			@ManhourCode,
			@Hours,
			@Days,
			@DurationTicks,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Employee_Id,
			@Income_Id,
			@Payroll_Id,
			@Manhour_Id,
			@ManhourCode,
			@Hours,
			@Days,
			@DurationTicks,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_ManhourInput_xpoView_update]
ON [ManhourInput_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[Employee_Id],
			i.[Income_Id],
			i.[Payroll_Id],
			d.[Manhour_Id] as [old_Manhour_Id],
			i.[Manhour_Id],
			d.[ManhourCode] as [old_ManhourCode],
			i.[ManhourCode],
			d.[Hours] as [old_Hours],
			i.[Hours],
			d.[Days] as [old_Days],
			i.[Days],
			d.[DurationTicks] as [old_DurationTicks],
			i.[DurationTicks],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[Employee_Id] = d.[Employee_Id] AND
				i.[Income_Id] = d.[Income_Id] AND
				i.[Payroll_Id] = d.[Payroll_Id]
	OPEN @cur
	DECLARE @Employee_Id int
	DECLARE @Income_Id nvarchar(40)
	DECLARE @Payroll_Id int
	DECLARE @old_Manhour_Id int
	DECLARE @Manhour_Id int
	DECLARE @old_ManhourCode nvarchar(35)
	DECLARE @ManhourCode nvarchar(35)
	DECLARE @old_Hours money
	DECLARE @Hours money
	DECLARE @old_Days money
	DECLARE @Days money
	DECLARE @old_DurationTicks bigint
	DECLARE @DurationTicks bigint
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Employee_Id,
		@Income_Id,
		@Payroll_Id,
		@old_Manhour_Id,
		@Manhour_Id,
		@old_ManhourCode,
		@ManhourCode,
		@old_Hours,
		@Hours,
		@old_Days,
		@Days,
		@old_DurationTicks,
		@DurationTicks,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_ManhourInput_xpoView_update]
			@Employee_Id,
			@Income_Id,
			@Payroll_Id,
			@old_Manhour_Id,
			@Manhour_Id,
			@old_ManhourCode,
			@ManhourCode,
			@old_Hours,
			@Hours,
			@old_Days,
			@Days,
			@old_DurationTicks,
			@DurationTicks,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Employee_Id,
			@Income_Id,
			@Payroll_Id,
			@old_Manhour_Id,
			@Manhour_Id,
			@old_ManhourCode,
			@ManhourCode,
			@old_Hours,
			@Hours,
			@old_Days,
			@Days,
			@old_DurationTicks,
			@DurationTicks,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_ManhourInput_xpoView_delete]
ON [ManhourInput_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[Employee_Id],
			[Income_Id],
			[Payroll_Id],
			[Manhour_Id],
			[ManhourCode],
			[Hours],
			[Days],
			[DurationTicks],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @Employee_Id int
	DECLARE @Income_Id nvarchar(40)
	DECLARE @Payroll_Id int
	DECLARE @Manhour_Id int
	DECLARE @ManhourCode nvarchar(35)
	DECLARE @Hours money
	DECLARE @Days money
	DECLARE @DurationTicks bigint
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Employee_Id,
		@Income_Id,
		@Payroll_Id,
		@Manhour_Id,
		@ManhourCode,
		@Hours,
		@Days,
		@DurationTicks,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_ManhourInput_xpoView_delete]
			@Employee_Id,
			@Income_Id,
			@Payroll_Id,
			@Manhour_Id,
			@ManhourCode,
			@Hours,
			@Days,
			@DurationTicks,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Employee_Id,
			@Income_Id,
			@Payroll_Id,
			@Manhour_Id,
			@ManhourCode,
			@Hours,
			@Days,
			@DurationTicks,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [ManhourDeduction_xpoView] AS
	SELECT
		[Employee_ID],
		[Payroll_Id],
		[Deduction_Id],
		[ManhourDeduction_Id],
		[ManhourCode],
		[DurationTicks],
		[Absences_days],
		[Absences_hours],
		[Undertime_days],
		[Undertime_hours],
		[TotalHours],
		[TotalDays],
		[OptimisticLockField],
		[GCRecord]
	FROM [ManhourDeduction]
GO
CREATE PROCEDURE [sp_ManhourDeduction_xpoView_insert]
	@Employee_ID int,
	@Payroll_Id int,
	@Deduction_Id nvarchar(20),
	@ManhourDeduction_Id int,
	@ManhourCode nvarchar(35),
	@DurationTicks bigint,
	@Absences_days money,
	@Absences_hours money,
	@Undertime_days money,
	@Undertime_hours money,
	@TotalHours money,
	@TotalDays money,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [ManhourDeduction](
			[Employee_ID],
			[Payroll_Id],
			[Deduction_Id],
			[ManhourDeduction_Id],
			[ManhourCode],
			[DurationTicks],
			[Absences_days],
			[Absences_hours],
			[Undertime_days],
			[Undertime_hours],
			[TotalHours],
			[TotalDays],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@Employee_ID,
			@Payroll_Id,
			@Deduction_Id,
			@ManhourDeduction_Id,
			@ManhourCode,
			@DurationTicks,
			@Absences_days,
			@Absences_hours,
			@Undertime_days,
			@Undertime_hours,
			@TotalHours,
			@TotalDays,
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
CREATE PROCEDURE [sp_ManhourDeduction_xpoView_update]
	@Employee_ID int,
	@Payroll_Id int,
	@Deduction_Id nvarchar(20),
	@old_ManhourDeduction_Id int,
	@ManhourDeduction_Id int,
	@old_ManhourCode nvarchar(35),
	@ManhourCode nvarchar(35),
	@old_DurationTicks bigint,
	@DurationTicks bigint,
	@old_Absences_days money,
	@Absences_days money,
	@old_Absences_hours money,
	@Absences_hours money,
	@old_Undertime_days money,
	@Undertime_days money,
	@old_Undertime_hours money,
	@Undertime_hours money,
	@old_TotalHours money,
	@TotalHours money,
	@old_TotalDays money,
	@TotalDays money,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [ManhourDeduction] SET
		[ManhourDeduction_Id]=@ManhourDeduction_Id,
		[ManhourCode]=@ManhourCode,
		[DurationTicks]=@DurationTicks,
		[Absences_days]=@Absences_days,
		[Absences_hours]=@Absences_hours,
		[Undertime_days]=@Undertime_days,
		[Undertime_hours]=@Undertime_hours,
		[TotalHours]=@TotalHours,
		[TotalDays]=@TotalDays,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[Employee_ID] = @Employee_ID AND
		[Payroll_Id] = @Payroll_Id AND
		[Deduction_Id] = @Deduction_Id
GO
CREATE PROCEDURE [sp_ManhourDeduction_xpoView_delete]
	@Employee_ID int,
	@Payroll_Id int,
	@Deduction_Id nvarchar(20),
	@old_ManhourDeduction_Id int,
	@old_ManhourCode nvarchar(35),
	@old_DurationTicks bigint,
	@old_Absences_days money,
	@old_Absences_hours money,
	@old_Undertime_days money,
	@old_Undertime_hours money,
	@old_TotalHours money,
	@old_TotalDays money,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [ManhourDeduction] WHERE
		[Employee_ID] = @Employee_ID AND
		[Payroll_Id] = @Payroll_Id AND
		[Deduction_Id] = @Deduction_Id
GO
CREATE TRIGGER [t_ManhourDeduction_xpoView_insert]
ON [ManhourDeduction_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[Employee_ID],
			[Payroll_Id],
			[Deduction_Id],
			[ManhourDeduction_Id],
			[ManhourCode],
			[DurationTicks],
			[Absences_days],
			[Absences_hours],
			[Undertime_days],
			[Undertime_hours],
			[TotalHours],
			[TotalDays],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @Employee_ID int
	DECLARE @Payroll_Id int
	DECLARE @Deduction_Id nvarchar(20)
	DECLARE @ManhourDeduction_Id int
	DECLARE @ManhourCode nvarchar(35)
	DECLARE @DurationTicks bigint
	DECLARE @Absences_days money
	DECLARE @Absences_hours money
	DECLARE @Undertime_days money
	DECLARE @Undertime_hours money
	DECLARE @TotalHours money
	DECLARE @TotalDays money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Employee_ID,
		@Payroll_Id,
		@Deduction_Id,
		@ManhourDeduction_Id,
		@ManhourCode,
		@DurationTicks,
		@Absences_days,
		@Absences_hours,
		@Undertime_days,
		@Undertime_hours,
		@TotalHours,
		@TotalDays,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_ManhourDeduction_xpoView_insert]
			@Employee_ID,
			@Payroll_Id,
			@Deduction_Id,
			@ManhourDeduction_Id,
			@ManhourCode,
			@DurationTicks,
			@Absences_days,
			@Absences_hours,
			@Undertime_days,
			@Undertime_hours,
			@TotalHours,
			@TotalDays,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Employee_ID,
			@Payroll_Id,
			@Deduction_Id,
			@ManhourDeduction_Id,
			@ManhourCode,
			@DurationTicks,
			@Absences_days,
			@Absences_hours,
			@Undertime_days,
			@Undertime_hours,
			@TotalHours,
			@TotalDays,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_ManhourDeduction_xpoView_update]
ON [ManhourDeduction_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[Employee_ID],
			i.[Payroll_Id],
			i.[Deduction_Id],
			d.[ManhourDeduction_Id] as [old_ManhourDeduction_Id],
			i.[ManhourDeduction_Id],
			d.[ManhourCode] as [old_ManhourCode],
			i.[ManhourCode],
			d.[DurationTicks] as [old_DurationTicks],
			i.[DurationTicks],
			d.[Absences_days] as [old_Absences_days],
			i.[Absences_days],
			d.[Absences_hours] as [old_Absences_hours],
			i.[Absences_hours],
			d.[Undertime_days] as [old_Undertime_days],
			i.[Undertime_days],
			d.[Undertime_hours] as [old_Undertime_hours],
			i.[Undertime_hours],
			d.[TotalHours] as [old_TotalHours],
			i.[TotalHours],
			d.[TotalDays] as [old_TotalDays],
			i.[TotalDays],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[Employee_ID] = d.[Employee_ID] AND
				i.[Payroll_Id] = d.[Payroll_Id] AND
				i.[Deduction_Id] = d.[Deduction_Id]
	OPEN @cur
	DECLARE @Employee_ID int
	DECLARE @Payroll_Id int
	DECLARE @Deduction_Id nvarchar(20)
	DECLARE @old_ManhourDeduction_Id int
	DECLARE @ManhourDeduction_Id int
	DECLARE @old_ManhourCode nvarchar(35)
	DECLARE @ManhourCode nvarchar(35)
	DECLARE @old_DurationTicks bigint
	DECLARE @DurationTicks bigint
	DECLARE @old_Absences_days money
	DECLARE @Absences_days money
	DECLARE @old_Absences_hours money
	DECLARE @Absences_hours money
	DECLARE @old_Undertime_days money
	DECLARE @Undertime_days money
	DECLARE @old_Undertime_hours money
	DECLARE @Undertime_hours money
	DECLARE @old_TotalHours money
	DECLARE @TotalHours money
	DECLARE @old_TotalDays money
	DECLARE @TotalDays money
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Employee_ID,
		@Payroll_Id,
		@Deduction_Id,
		@old_ManhourDeduction_Id,
		@ManhourDeduction_Id,
		@old_ManhourCode,
		@ManhourCode,
		@old_DurationTicks,
		@DurationTicks,
		@old_Absences_days,
		@Absences_days,
		@old_Absences_hours,
		@Absences_hours,
		@old_Undertime_days,
		@Undertime_days,
		@old_Undertime_hours,
		@Undertime_hours,
		@old_TotalHours,
		@TotalHours,
		@old_TotalDays,
		@TotalDays,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_ManhourDeduction_xpoView_update]
			@Employee_ID,
			@Payroll_Id,
			@Deduction_Id,
			@old_ManhourDeduction_Id,
			@ManhourDeduction_Id,
			@old_ManhourCode,
			@ManhourCode,
			@old_DurationTicks,
			@DurationTicks,
			@old_Absences_days,
			@Absences_days,
			@old_Absences_hours,
			@Absences_hours,
			@old_Undertime_days,
			@Undertime_days,
			@old_Undertime_hours,
			@Undertime_hours,
			@old_TotalHours,
			@TotalHours,
			@old_TotalDays,
			@TotalDays,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Employee_ID,
			@Payroll_Id,
			@Deduction_Id,
			@old_ManhourDeduction_Id,
			@ManhourDeduction_Id,
			@old_ManhourCode,
			@ManhourCode,
			@old_DurationTicks,
			@DurationTicks,
			@old_Absences_days,
			@Absences_days,
			@old_Absences_hours,
			@Absences_hours,
			@old_Undertime_days,
			@Undertime_days,
			@old_Undertime_hours,
			@Undertime_hours,
			@old_TotalHours,
			@TotalHours,
			@old_TotalDays,
			@TotalDays,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_ManhourDeduction_xpoView_delete]
ON [ManhourDeduction_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[Employee_ID],
			[Payroll_Id],
			[Deduction_Id],
			[ManhourDeduction_Id],
			[ManhourCode],
			[DurationTicks],
			[Absences_days],
			[Absences_hours],
			[Undertime_days],
			[Undertime_hours],
			[TotalHours],
			[TotalDays],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @Employee_ID int
	DECLARE @Payroll_Id int
	DECLARE @Deduction_Id nvarchar(20)
	DECLARE @ManhourDeduction_Id int
	DECLARE @ManhourCode nvarchar(35)
	DECLARE @DurationTicks bigint
	DECLARE @Absences_days money
	DECLARE @Absences_hours money
	DECLARE @Undertime_days money
	DECLARE @Undertime_hours money
	DECLARE @TotalHours money
	DECLARE @TotalDays money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Employee_ID,
		@Payroll_Id,
		@Deduction_Id,
		@ManhourDeduction_Id,
		@ManhourCode,
		@DurationTicks,
		@Absences_days,
		@Absences_hours,
		@Undertime_days,
		@Undertime_hours,
		@TotalHours,
		@TotalDays,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_ManhourDeduction_xpoView_delete]
			@Employee_ID,
			@Payroll_Id,
			@Deduction_Id,
			@ManhourDeduction_Id,
			@ManhourCode,
			@DurationTicks,
			@Absences_days,
			@Absences_hours,
			@Undertime_days,
			@Undertime_hours,
			@TotalHours,
			@TotalDays,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Employee_ID,
			@Payroll_Id,
			@Deduction_Id,
			@ManhourDeduction_Id,
			@ManhourCode,
			@DurationTicks,
			@Absences_days,
			@Absences_hours,
			@Undertime_days,
			@Undertime_hours,
			@TotalHours,
			@TotalDays,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [ManhourJournal_xpoView] AS
	SELECT
		[ManhourJournal_Id] AS XpoIdentityColumn,
		[Payroll_Id],
		[Employee_Id],
		[Income_Id],
		[Hours],
		[Days],
		[OptimisticLockField],
		[GCRecord]
	FROM [ManhourJournal]
GO
CREATE PROCEDURE [sp_ManhourJournal_xpoView_insert]
	@XpoIdentityColumn int OUT,
	@Payroll_Id int,
	@Employee_Id int,
	@Income_Id nvarchar(40),
	@Hours money,
	@Days money,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [ManhourJournal](
			[Payroll_Id],
			[Employee_Id],
			[Income_Id],
			[Hours],
			[Days],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@Payroll_Id,
			@Employee_Id,
			@Income_Id,
			@Hours,
			@Days,
			@OptimisticLockField,
			@GCRecord
		);
		SET @XpoIdentityColumn = SCOPE_IDENTITY();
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
CREATE PROCEDURE [sp_ManhourJournal_xpoView_update]
	@ManhourJournal_Id int,
	@old_Payroll_Id int,
	@Payroll_Id int,
	@old_Employee_Id int,
	@Employee_Id int,
	@old_Income_Id nvarchar(40),
	@Income_Id nvarchar(40),
	@old_Hours money,
	@Hours money,
	@old_Days money,
	@Days money,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [ManhourJournal] SET
		[Payroll_Id]=@Payroll_Id,
		[Employee_Id]=@Employee_Id,
		[Income_Id]=@Income_Id,
		[Hours]=@Hours,
		[Days]=@Days,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[ManhourJournal_Id] = @ManhourJournal_Id
GO
CREATE PROCEDURE [sp_ManhourJournal_xpoView_delete]
	@ManhourJournal_Id int,
	@old_Payroll_Id int,
	@old_Employee_Id int,
	@old_Income_Id nvarchar(40),
	@old_Hours money,
	@old_Days money,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [ManhourJournal] WHERE
		[ManhourJournal_Id] = @ManhourJournal_Id
GO
CREATE TRIGGER [t_ManhourJournal_xpoView_insert]
ON [ManhourJournal_xpoView]
INSTEAD OF INSERT AS
BEGIN
	RAISERROR('Use sp_ManhourJournal_xpoView_insert instead', 16, 1, null);
END
GO
CREATE TRIGGER [t_ManhourJournal_xpoView_update]
ON [ManhourJournal_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[XpoIdentityColumn],
			d.[Payroll_Id] as [old_Payroll_Id],
			i.[Payroll_Id],
			d.[Employee_Id] as [old_Employee_Id],
			i.[Employee_Id],
			d.[Income_Id] as [old_Income_Id],
			i.[Income_Id],
			d.[Hours] as [old_Hours],
			i.[Hours],
			d.[Days] as [old_Days],
			i.[Days],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[XpoIdentityColumn] = d.[XpoIdentityColumn]
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @old_Payroll_Id int
	DECLARE @Payroll_Id int
	DECLARE @old_Employee_Id int
	DECLARE @Employee_Id int
	DECLARE @old_Income_Id nvarchar(40)
	DECLARE @Income_Id nvarchar(40)
	DECLARE @old_Hours money
	DECLARE @Hours money
	DECLARE @old_Days money
	DECLARE @Days money
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@old_Payroll_Id,
		@Payroll_Id,
		@old_Employee_Id,
		@Employee_Id,
		@old_Income_Id,
		@Income_Id,
		@old_Hours,
		@Hours,
		@old_Days,
		@Days,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_ManhourJournal_xpoView_update]
			@XpoIdentityColumn,
			@old_Payroll_Id,
			@Payroll_Id,
			@old_Employee_Id,
			@Employee_Id,
			@old_Income_Id,
			@Income_Id,
			@old_Hours,
			@Hours,
			@old_Days,
			@Days,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@old_Payroll_Id,
			@Payroll_Id,
			@old_Employee_Id,
			@Employee_Id,
			@old_Income_Id,
			@Income_Id,
			@old_Hours,
			@Hours,
			@old_Days,
			@Days,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_ManhourJournal_xpoView_delete]
ON [ManhourJournal_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[XpoIdentityColumn],
			[Payroll_Id],
			[Employee_Id],
			[Income_Id],
			[Hours],
			[Days],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @Payroll_Id int
	DECLARE @Employee_Id int
	DECLARE @Income_Id nvarchar(40)
	DECLARE @Hours money
	DECLARE @Days money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@Payroll_Id,
		@Employee_Id,
		@Income_Id,
		@Hours,
		@Days,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_ManhourJournal_xpoView_delete]
			@XpoIdentityColumn,
			@Payroll_Id,
			@Employee_Id,
			@Income_Id,
			@Hours,
			@Days,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@Payroll_Id,
			@Employee_Id,
			@Income_Id,
			@Hours,
			@Days,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [PagIBIG_xpoView] AS
	SELECT
		[MinimumSalary],
		[MaximumSalary],
		[HDMFId],
		[EmployerPercentage],
		[EmployeePercentage],
		[OptimisticLockField],
		[GCRecord]
	FROM [PagIBIG]
GO
CREATE PROCEDURE [sp_PagIBIG_xpoView_insert]
	@MinimumSalary money,
	@MaximumSalary money,
	@HDMFId int,
	@EmployerPercentage money,
	@EmployeePercentage money,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [PagIBIG](
			[MinimumSalary],
			[MaximumSalary],
			[HDMFId],
			[EmployerPercentage],
			[EmployeePercentage],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@MinimumSalary,
			@MaximumSalary,
			@HDMFId,
			@EmployerPercentage,
			@EmployeePercentage,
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
CREATE PROCEDURE [sp_PagIBIG_xpoView_update]
	@MinimumSalary money,
	@MaximumSalary money,
	@old_HDMFId int,
	@HDMFId int,
	@old_EmployerPercentage money,
	@EmployerPercentage money,
	@old_EmployeePercentage money,
	@EmployeePercentage money,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [PagIBIG] SET
		[HDMFId]=@HDMFId,
		[EmployerPercentage]=@EmployerPercentage,
		[EmployeePercentage]=@EmployeePercentage,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[MinimumSalary] = @MinimumSalary AND
		[MaximumSalary] = @MaximumSalary
GO
CREATE PROCEDURE [sp_PagIBIG_xpoView_delete]
	@MinimumSalary money,
	@MaximumSalary money,
	@old_HDMFId int,
	@old_EmployerPercentage money,
	@old_EmployeePercentage money,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [PagIBIG] WHERE
		[MinimumSalary] = @MinimumSalary AND
		[MaximumSalary] = @MaximumSalary
GO
CREATE TRIGGER [t_PagIBIG_xpoView_insert]
ON [PagIBIG_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[MinimumSalary],
			[MaximumSalary],
			[HDMFId],
			[EmployerPercentage],
			[EmployeePercentage],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @MinimumSalary money
	DECLARE @MaximumSalary money
	DECLARE @HDMFId int
	DECLARE @EmployerPercentage money
	DECLARE @EmployeePercentage money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@MinimumSalary,
		@MaximumSalary,
		@HDMFId,
		@EmployerPercentage,
		@EmployeePercentage,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PagIBIG_xpoView_insert]
			@MinimumSalary,
			@MaximumSalary,
			@HDMFId,
			@EmployerPercentage,
			@EmployeePercentage,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@MinimumSalary,
			@MaximumSalary,
			@HDMFId,
			@EmployerPercentage,
			@EmployeePercentage,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_PagIBIG_xpoView_update]
ON [PagIBIG_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[MinimumSalary],
			i.[MaximumSalary],
			d.[HDMFId] as [old_HDMFId],
			i.[HDMFId],
			d.[EmployerPercentage] as [old_EmployerPercentage],
			i.[EmployerPercentage],
			d.[EmployeePercentage] as [old_EmployeePercentage],
			i.[EmployeePercentage],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[MinimumSalary] = d.[MinimumSalary] AND
				i.[MaximumSalary] = d.[MaximumSalary]
	OPEN @cur
	DECLARE @MinimumSalary money
	DECLARE @MaximumSalary money
	DECLARE @old_HDMFId int
	DECLARE @HDMFId int
	DECLARE @old_EmployerPercentage money
	DECLARE @EmployerPercentage money
	DECLARE @old_EmployeePercentage money
	DECLARE @EmployeePercentage money
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@MinimumSalary,
		@MaximumSalary,
		@old_HDMFId,
		@HDMFId,
		@old_EmployerPercentage,
		@EmployerPercentage,
		@old_EmployeePercentage,
		@EmployeePercentage,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PagIBIG_xpoView_update]
			@MinimumSalary,
			@MaximumSalary,
			@old_HDMFId,
			@HDMFId,
			@old_EmployerPercentage,
			@EmployerPercentage,
			@old_EmployeePercentage,
			@EmployeePercentage,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@MinimumSalary,
			@MaximumSalary,
			@old_HDMFId,
			@HDMFId,
			@old_EmployerPercentage,
			@EmployerPercentage,
			@old_EmployeePercentage,
			@EmployeePercentage,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_PagIBIG_xpoView_delete]
ON [PagIBIG_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[MinimumSalary],
			[MaximumSalary],
			[HDMFId],
			[EmployerPercentage],
			[EmployeePercentage],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @MinimumSalary money
	DECLARE @MaximumSalary money
	DECLARE @HDMFId int
	DECLARE @EmployerPercentage money
	DECLARE @EmployeePercentage money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@MinimumSalary,
		@MaximumSalary,
		@HDMFId,
		@EmployerPercentage,
		@EmployeePercentage,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PagIBIG_xpoView_delete]
			@MinimumSalary,
			@MaximumSalary,
			@HDMFId,
			@EmployerPercentage,
			@EmployeePercentage,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@MinimumSalary,
			@MaximumSalary,
			@HDMFId,
			@EmployerPercentage,
			@EmployeePercentage,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [PayrollGroup_xpoView] AS
	SELECT
		[GroupCode],
		[Description],
		[OptimisticLockField],
		[GCRecord]
	FROM [PayrollGroup]
GO
CREATE PROCEDURE [sp_PayrollGroup_xpoView_insert]
	@GroupCode nvarchar(2),
	@Description nvarchar(50),
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [PayrollGroup](
			[GroupCode],
			[Description],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@GroupCode,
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
CREATE PROCEDURE [sp_PayrollGroup_xpoView_update]
	@GroupCode nvarchar(2),
	@old_Description nvarchar(50),
	@Description nvarchar(50),
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [PayrollGroup] SET
		[Description]=@Description,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[GroupCode] = @GroupCode
GO
CREATE PROCEDURE [sp_PayrollGroup_xpoView_delete]
	@GroupCode nvarchar(2),
	@old_Description nvarchar(50),
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [PayrollGroup] WHERE
		[GroupCode] = @GroupCode
GO
CREATE TRIGGER [t_PayrollGroup_xpoView_insert]
ON [PayrollGroup_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[GroupCode],
			[Description],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @GroupCode nvarchar(2)
	DECLARE @Description nvarchar(50)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@GroupCode,
		@Description,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PayrollGroup_xpoView_insert]
			@GroupCode,
			@Description,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@GroupCode,
			@Description,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_PayrollGroup_xpoView_update]
ON [PayrollGroup_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[GroupCode],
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
				i.[GroupCode] = d.[GroupCode]
	OPEN @cur
	DECLARE @GroupCode nvarchar(2)
	DECLARE @old_Description nvarchar(50)
	DECLARE @Description nvarchar(50)
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@GroupCode,
		@old_Description,
		@Description,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PayrollGroup_xpoView_update]
			@GroupCode,
			@old_Description,
			@Description,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@GroupCode,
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
CREATE TRIGGER [t_PayrollGroup_xpoView_delete]
ON [PayrollGroup_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[GroupCode],
			[Description],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @GroupCode nvarchar(2)
	DECLARE @Description nvarchar(50)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@GroupCode,
		@Description,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PayrollGroup_xpoView_delete]
			@GroupCode,
			@Description,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@GroupCode,
			@Description,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [PayrollJournal_xpoView] AS
	SELECT
		[PJournal_ID] AS XpoIdentityColumn,
		[Payroll_ID],
		[Employee_ID],
		[OfficeCode],
		[JobPositionCode],
		[GrossSalary],
		[PERA],
		[AdCom],
		[OtherIncome],
		[ManhourDeduction],
		[GrossIncome],
		[ThirteenthMonth],
		[IncomeTaxWithHeld],
		[GSISSS_EmployerShare],
		[GSISSS_EmployeeShare],
		[ECC],
		[PHIC_EmployerShare],
		[PHIC_EmployeeShare],
		[HDMF_EmployerShare],
		[HDMF_EmployeeShare],
		[PersonalDeduction],
		[GrossDeduction],
		[NetPay],
		[NetPay1stHalf],
		[NetPay2ndHalf],
		[DaysHoursWorked],
		[Absences],
		[Undertime],
		[SalaryRate],
		[RegularOT],
		[RestDay],
		[RestDayOT],
		[SpecialHoliday],
		[SpecialHolidayOT],
		[RegularHoliday],
		[RegularHolidayOT],
		[RestDaySpecialHoliday],
		[RestDaySpecialHolidayOT],
		[RestDayRegularHoliday],
		[RestDayRegularHolidayOT],
		[NightPremium1],
		[NightPremium2],
		[OptimisticLockField],
		[GCRecord]
	FROM [PayrollJournal]
GO
CREATE PROCEDURE [sp_PayrollJournal_xpoView_insert]
	@XpoIdentityColumn int OUT,
	@Payroll_ID int,
	@Employee_ID int,
	@OfficeCode nvarchar(10),
	@JobPositionCode int,
	@GrossSalary money,
	@PERA money,
	@AdCom money,
	@OtherIncome money,
	@ManhourDeduction money,
	@GrossIncome money,
	@ThirteenthMonth money,
	@IncomeTaxWithHeld money,
	@GSISSS_EmployerShare money,
	@GSISSS_EmployeeShare money,
	@ECC money,
	@PHIC_EmployerShare money,
	@PHIC_EmployeeShare money,
	@HDMF_EmployerShare money,
	@HDMF_EmployeeShare money,
	@PersonalDeduction money,
	@GrossDeduction money,
	@NetPay money,
	@NetPay1stHalf money,
	@NetPay2ndHalf money,
	@DaysHoursWorked money,
	@Absences money,
	@Undertime money,
	@SalaryRate money,
	@RegularOT money,
	@RestDay money,
	@RestDayOT money,
	@SpecialHoliday money,
	@SpecialHolidayOT money,
	@RegularHoliday money,
	@RegularHolidayOT money,
	@RestDaySpecialHoliday money,
	@RestDaySpecialHolidayOT money,
	@RestDayRegularHoliday money,
	@RestDayRegularHolidayOT money,
	@NightPremium1 money,
	@NightPremium2 money,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [PayrollJournal](
			[Payroll_ID],
			[Employee_ID],
			[OfficeCode],
			[JobPositionCode],
			[GrossSalary],
			[PERA],
			[AdCom],
			[OtherIncome],
			[ManhourDeduction],
			[GrossIncome],
			[ThirteenthMonth],
			[IncomeTaxWithHeld],
			[GSISSS_EmployerShare],
			[GSISSS_EmployeeShare],
			[ECC],
			[PHIC_EmployerShare],
			[PHIC_EmployeeShare],
			[HDMF_EmployerShare],
			[HDMF_EmployeeShare],
			[PersonalDeduction],
			[GrossDeduction],
			[NetPay],
			[NetPay1stHalf],
			[NetPay2ndHalf],
			[DaysHoursWorked],
			[Absences],
			[Undertime],
			[SalaryRate],
			[RegularOT],
			[RestDay],
			[RestDayOT],
			[SpecialHoliday],
			[SpecialHolidayOT],
			[RegularHoliday],
			[RegularHolidayOT],
			[RestDaySpecialHoliday],
			[RestDaySpecialHolidayOT],
			[RestDayRegularHoliday],
			[RestDayRegularHolidayOT],
			[NightPremium1],
			[NightPremium2],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@Payroll_ID,
			@Employee_ID,
			@OfficeCode,
			@JobPositionCode,
			@GrossSalary,
			@PERA,
			@AdCom,
			@OtherIncome,
			@ManhourDeduction,
			@GrossIncome,
			@ThirteenthMonth,
			@IncomeTaxWithHeld,
			@GSISSS_EmployerShare,
			@GSISSS_EmployeeShare,
			@ECC,
			@PHIC_EmployerShare,
			@PHIC_EmployeeShare,
			@HDMF_EmployerShare,
			@HDMF_EmployeeShare,
			@PersonalDeduction,
			@GrossDeduction,
			@NetPay,
			@NetPay1stHalf,
			@NetPay2ndHalf,
			@DaysHoursWorked,
			@Absences,
			@Undertime,
			@SalaryRate,
			@RegularOT,
			@RestDay,
			@RestDayOT,
			@SpecialHoliday,
			@SpecialHolidayOT,
			@RegularHoliday,
			@RegularHolidayOT,
			@RestDaySpecialHoliday,
			@RestDaySpecialHolidayOT,
			@RestDayRegularHoliday,
			@RestDayRegularHolidayOT,
			@NightPremium1,
			@NightPremium2,
			@OptimisticLockField,
			@GCRecord
		);
		SET @XpoIdentityColumn = SCOPE_IDENTITY();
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
CREATE PROCEDURE [sp_PayrollJournal_xpoView_update]
	@PJournal_ID int,
	@old_Payroll_ID int,
	@Payroll_ID int,
	@old_Employee_ID int,
	@Employee_ID int,
	@old_OfficeCode nvarchar(10),
	@OfficeCode nvarchar(10),
	@old_JobPositionCode int,
	@JobPositionCode int,
	@old_GrossSalary money,
	@GrossSalary money,
	@old_PERA money,
	@PERA money,
	@old_AdCom money,
	@AdCom money,
	@old_OtherIncome money,
	@OtherIncome money,
	@old_ManhourDeduction money,
	@ManhourDeduction money,
	@old_GrossIncome money,
	@GrossIncome money,
	@old_ThirteenthMonth money,
	@ThirteenthMonth money,
	@old_IncomeTaxWithHeld money,
	@IncomeTaxWithHeld money,
	@old_GSISSS_EmployerShare money,
	@GSISSS_EmployerShare money,
	@old_GSISSS_EmployeeShare money,
	@GSISSS_EmployeeShare money,
	@old_ECC money,
	@ECC money,
	@old_PHIC_EmployerShare money,
	@PHIC_EmployerShare money,
	@old_PHIC_EmployeeShare money,
	@PHIC_EmployeeShare money,
	@old_HDMF_EmployerShare money,
	@HDMF_EmployerShare money,
	@old_HDMF_EmployeeShare money,
	@HDMF_EmployeeShare money,
	@old_PersonalDeduction money,
	@PersonalDeduction money,
	@old_GrossDeduction money,
	@GrossDeduction money,
	@old_NetPay money,
	@NetPay money,
	@old_NetPay1stHalf money,
	@NetPay1stHalf money,
	@old_NetPay2ndHalf money,
	@NetPay2ndHalf money,
	@old_DaysHoursWorked money,
	@DaysHoursWorked money,
	@old_Absences money,
	@Absences money,
	@old_Undertime money,
	@Undertime money,
	@old_SalaryRate money,
	@SalaryRate money,
	@old_RegularOT money,
	@RegularOT money,
	@old_RestDay money,
	@RestDay money,
	@old_RestDayOT money,
	@RestDayOT money,
	@old_SpecialHoliday money,
	@SpecialHoliday money,
	@old_SpecialHolidayOT money,
	@SpecialHolidayOT money,
	@old_RegularHoliday money,
	@RegularHoliday money,
	@old_RegularHolidayOT money,
	@RegularHolidayOT money,
	@old_RestDaySpecialHoliday money,
	@RestDaySpecialHoliday money,
	@old_RestDaySpecialHolidayOT money,
	@RestDaySpecialHolidayOT money,
	@old_RestDayRegularHoliday money,
	@RestDayRegularHoliday money,
	@old_RestDayRegularHolidayOT money,
	@RestDayRegularHolidayOT money,
	@old_NightPremium1 money,
	@NightPremium1 money,
	@old_NightPremium2 money,
	@NightPremium2 money,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [PayrollJournal] SET
		[Payroll_ID]=@Payroll_ID,
		[Employee_ID]=@Employee_ID,
		[OfficeCode]=@OfficeCode,
		[JobPositionCode]=@JobPositionCode,
		[GrossSalary]=@GrossSalary,
		[PERA]=@PERA,
		[AdCom]=@AdCom,
		[OtherIncome]=@OtherIncome,
		[ManhourDeduction]=@ManhourDeduction,
		[GrossIncome]=@GrossIncome,
		[ThirteenthMonth]=@ThirteenthMonth,
		[IncomeTaxWithHeld]=@IncomeTaxWithHeld,
		[GSISSS_EmployerShare]=@GSISSS_EmployerShare,
		[GSISSS_EmployeeShare]=@GSISSS_EmployeeShare,
		[ECC]=@ECC,
		[PHIC_EmployerShare]=@PHIC_EmployerShare,
		[PHIC_EmployeeShare]=@PHIC_EmployeeShare,
		[HDMF_EmployerShare]=@HDMF_EmployerShare,
		[HDMF_EmployeeShare]=@HDMF_EmployeeShare,
		[PersonalDeduction]=@PersonalDeduction,
		[GrossDeduction]=@GrossDeduction,
		[NetPay]=@NetPay,
		[NetPay1stHalf]=@NetPay1stHalf,
		[NetPay2ndHalf]=@NetPay2ndHalf,
		[DaysHoursWorked]=@DaysHoursWorked,
		[Absences]=@Absences,
		[Undertime]=@Undertime,
		[SalaryRate]=@SalaryRate,
		[RegularOT]=@RegularOT,
		[RestDay]=@RestDay,
		[RestDayOT]=@RestDayOT,
		[SpecialHoliday]=@SpecialHoliday,
		[SpecialHolidayOT]=@SpecialHolidayOT,
		[RegularHoliday]=@RegularHoliday,
		[RegularHolidayOT]=@RegularHolidayOT,
		[RestDaySpecialHoliday]=@RestDaySpecialHoliday,
		[RestDaySpecialHolidayOT]=@RestDaySpecialHolidayOT,
		[RestDayRegularHoliday]=@RestDayRegularHoliday,
		[RestDayRegularHolidayOT]=@RestDayRegularHolidayOT,
		[NightPremium1]=@NightPremium1,
		[NightPremium2]=@NightPremium2,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[PJournal_ID] = @PJournal_ID
GO
CREATE PROCEDURE [sp_PayrollJournal_xpoView_delete]
	@PJournal_ID int,
	@old_Payroll_ID int,
	@old_Employee_ID int,
	@old_OfficeCode nvarchar(10),
	@old_JobPositionCode int,
	@old_GrossSalary money,
	@old_PERA money,
	@old_AdCom money,
	@old_OtherIncome money,
	@old_ManhourDeduction money,
	@old_GrossIncome money,
	@old_ThirteenthMonth money,
	@old_IncomeTaxWithHeld money,
	@old_GSISSS_EmployerShare money,
	@old_GSISSS_EmployeeShare money,
	@old_ECC money,
	@old_PHIC_EmployerShare money,
	@old_PHIC_EmployeeShare money,
	@old_HDMF_EmployerShare money,
	@old_HDMF_EmployeeShare money,
	@old_PersonalDeduction money,
	@old_GrossDeduction money,
	@old_NetPay money,
	@old_NetPay1stHalf money,
	@old_NetPay2ndHalf money,
	@old_DaysHoursWorked money,
	@old_Absences money,
	@old_Undertime money,
	@old_SalaryRate money,
	@old_RegularOT money,
	@old_RestDay money,
	@old_RestDayOT money,
	@old_SpecialHoliday money,
	@old_SpecialHolidayOT money,
	@old_RegularHoliday money,
	@old_RegularHolidayOT money,
	@old_RestDaySpecialHoliday money,
	@old_RestDaySpecialHolidayOT money,
	@old_RestDayRegularHoliday money,
	@old_RestDayRegularHolidayOT money,
	@old_NightPremium1 money,
	@old_NightPremium2 money,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [PayrollJournal] WHERE
		[PJournal_ID] = @PJournal_ID
GO
CREATE TRIGGER [t_PayrollJournal_xpoView_insert]
ON [PayrollJournal_xpoView]
INSTEAD OF INSERT AS
BEGIN
	RAISERROR('Use sp_PayrollJournal_xpoView_insert instead', 16, 1, null);
END
GO
CREATE TRIGGER [t_PayrollJournal_xpoView_update]
ON [PayrollJournal_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[XpoIdentityColumn],
			d.[Payroll_ID] as [old_Payroll_ID],
			i.[Payroll_ID],
			d.[Employee_ID] as [old_Employee_ID],
			i.[Employee_ID],
			d.[OfficeCode] as [old_OfficeCode],
			i.[OfficeCode],
			d.[JobPositionCode] as [old_JobPositionCode],
			i.[JobPositionCode],
			d.[GrossSalary] as [old_GrossSalary],
			i.[GrossSalary],
			d.[PERA] as [old_PERA],
			i.[PERA],
			d.[AdCom] as [old_AdCom],
			i.[AdCom],
			d.[OtherIncome] as [old_OtherIncome],
			i.[OtherIncome],
			d.[ManhourDeduction] as [old_ManhourDeduction],
			i.[ManhourDeduction],
			d.[GrossIncome] as [old_GrossIncome],
			i.[GrossIncome],
			d.[ThirteenthMonth] as [old_ThirteenthMonth],
			i.[ThirteenthMonth],
			d.[IncomeTaxWithHeld] as [old_IncomeTaxWithHeld],
			i.[IncomeTaxWithHeld],
			d.[GSISSS_EmployerShare] as [old_GSISSS_EmployerShare],
			i.[GSISSS_EmployerShare],
			d.[GSISSS_EmployeeShare] as [old_GSISSS_EmployeeShare],
			i.[GSISSS_EmployeeShare],
			d.[ECC] as [old_ECC],
			i.[ECC],
			d.[PHIC_EmployerShare] as [old_PHIC_EmployerShare],
			i.[PHIC_EmployerShare],
			d.[PHIC_EmployeeShare] as [old_PHIC_EmployeeShare],
			i.[PHIC_EmployeeShare],
			d.[HDMF_EmployerShare] as [old_HDMF_EmployerShare],
			i.[HDMF_EmployerShare],
			d.[HDMF_EmployeeShare] as [old_HDMF_EmployeeShare],
			i.[HDMF_EmployeeShare],
			d.[PersonalDeduction] as [old_PersonalDeduction],
			i.[PersonalDeduction],
			d.[GrossDeduction] as [old_GrossDeduction],
			i.[GrossDeduction],
			d.[NetPay] as [old_NetPay],
			i.[NetPay],
			d.[NetPay1stHalf] as [old_NetPay1stHalf],
			i.[NetPay1stHalf],
			d.[NetPay2ndHalf] as [old_NetPay2ndHalf],
			i.[NetPay2ndHalf],
			d.[DaysHoursWorked] as [old_DaysHoursWorked],
			i.[DaysHoursWorked],
			d.[Absences] as [old_Absences],
			i.[Absences],
			d.[Undertime] as [old_Undertime],
			i.[Undertime],
			d.[SalaryRate] as [old_SalaryRate],
			i.[SalaryRate],
			d.[RegularOT] as [old_RegularOT],
			i.[RegularOT],
			d.[RestDay] as [old_RestDay],
			i.[RestDay],
			d.[RestDayOT] as [old_RestDayOT],
			i.[RestDayOT],
			d.[SpecialHoliday] as [old_SpecialHoliday],
			i.[SpecialHoliday],
			d.[SpecialHolidayOT] as [old_SpecialHolidayOT],
			i.[SpecialHolidayOT],
			d.[RegularHoliday] as [old_RegularHoliday],
			i.[RegularHoliday],
			d.[RegularHolidayOT] as [old_RegularHolidayOT],
			i.[RegularHolidayOT],
			d.[RestDaySpecialHoliday] as [old_RestDaySpecialHoliday],
			i.[RestDaySpecialHoliday],
			d.[RestDaySpecialHolidayOT] as [old_RestDaySpecialHolidayOT],
			i.[RestDaySpecialHolidayOT],
			d.[RestDayRegularHoliday] as [old_RestDayRegularHoliday],
			i.[RestDayRegularHoliday],
			d.[RestDayRegularHolidayOT] as [old_RestDayRegularHolidayOT],
			i.[RestDayRegularHolidayOT],
			d.[NightPremium1] as [old_NightPremium1],
			i.[NightPremium1],
			d.[NightPremium2] as [old_NightPremium2],
			i.[NightPremium2],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[XpoIdentityColumn] = d.[XpoIdentityColumn]
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @old_Payroll_ID int
	DECLARE @Payroll_ID int
	DECLARE @old_Employee_ID int
	DECLARE @Employee_ID int
	DECLARE @old_OfficeCode nvarchar(10)
	DECLARE @OfficeCode nvarchar(10)
	DECLARE @old_JobPositionCode int
	DECLARE @JobPositionCode int
	DECLARE @old_GrossSalary money
	DECLARE @GrossSalary money
	DECLARE @old_PERA money
	DECLARE @PERA money
	DECLARE @old_AdCom money
	DECLARE @AdCom money
	DECLARE @old_OtherIncome money
	DECLARE @OtherIncome money
	DECLARE @old_ManhourDeduction money
	DECLARE @ManhourDeduction money
	DECLARE @old_GrossIncome money
	DECLARE @GrossIncome money
	DECLARE @old_ThirteenthMonth money
	DECLARE @ThirteenthMonth money
	DECLARE @old_IncomeTaxWithHeld money
	DECLARE @IncomeTaxWithHeld money
	DECLARE @old_GSISSS_EmployerShare money
	DECLARE @GSISSS_EmployerShare money
	DECLARE @old_GSISSS_EmployeeShare money
	DECLARE @GSISSS_EmployeeShare money
	DECLARE @old_ECC money
	DECLARE @ECC money
	DECLARE @old_PHIC_EmployerShare money
	DECLARE @PHIC_EmployerShare money
	DECLARE @old_PHIC_EmployeeShare money
	DECLARE @PHIC_EmployeeShare money
	DECLARE @old_HDMF_EmployerShare money
	DECLARE @HDMF_EmployerShare money
	DECLARE @old_HDMF_EmployeeShare money
	DECLARE @HDMF_EmployeeShare money
	DECLARE @old_PersonalDeduction money
	DECLARE @PersonalDeduction money
	DECLARE @old_GrossDeduction money
	DECLARE @GrossDeduction money
	DECLARE @old_NetPay money
	DECLARE @NetPay money
	DECLARE @old_NetPay1stHalf money
	DECLARE @NetPay1stHalf money
	DECLARE @old_NetPay2ndHalf money
	DECLARE @NetPay2ndHalf money
	DECLARE @old_DaysHoursWorked money
	DECLARE @DaysHoursWorked money
	DECLARE @old_Absences money
	DECLARE @Absences money
	DECLARE @old_Undertime money
	DECLARE @Undertime money
	DECLARE @old_SalaryRate money
	DECLARE @SalaryRate money
	DECLARE @old_RegularOT money
	DECLARE @RegularOT money
	DECLARE @old_RestDay money
	DECLARE @RestDay money
	DECLARE @old_RestDayOT money
	DECLARE @RestDayOT money
	DECLARE @old_SpecialHoliday money
	DECLARE @SpecialHoliday money
	DECLARE @old_SpecialHolidayOT money
	DECLARE @SpecialHolidayOT money
	DECLARE @old_RegularHoliday money
	DECLARE @RegularHoliday money
	DECLARE @old_RegularHolidayOT money
	DECLARE @RegularHolidayOT money
	DECLARE @old_RestDaySpecialHoliday money
	DECLARE @RestDaySpecialHoliday money
	DECLARE @old_RestDaySpecialHolidayOT money
	DECLARE @RestDaySpecialHolidayOT money
	DECLARE @old_RestDayRegularHoliday money
	DECLARE @RestDayRegularHoliday money
	DECLARE @old_RestDayRegularHolidayOT money
	DECLARE @RestDayRegularHolidayOT money
	DECLARE @old_NightPremium1 money
	DECLARE @NightPremium1 money
	DECLARE @old_NightPremium2 money
	DECLARE @NightPremium2 money
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@old_Payroll_ID,
		@Payroll_ID,
		@old_Employee_ID,
		@Employee_ID,
		@old_OfficeCode,
		@OfficeCode,
		@old_JobPositionCode,
		@JobPositionCode,
		@old_GrossSalary,
		@GrossSalary,
		@old_PERA,
		@PERA,
		@old_AdCom,
		@AdCom,
		@old_OtherIncome,
		@OtherIncome,
		@old_ManhourDeduction,
		@ManhourDeduction,
		@old_GrossIncome,
		@GrossIncome,
		@old_ThirteenthMonth,
		@ThirteenthMonth,
		@old_IncomeTaxWithHeld,
		@IncomeTaxWithHeld,
		@old_GSISSS_EmployerShare,
		@GSISSS_EmployerShare,
		@old_GSISSS_EmployeeShare,
		@GSISSS_EmployeeShare,
		@old_ECC,
		@ECC,
		@old_PHIC_EmployerShare,
		@PHIC_EmployerShare,
		@old_PHIC_EmployeeShare,
		@PHIC_EmployeeShare,
		@old_HDMF_EmployerShare,
		@HDMF_EmployerShare,
		@old_HDMF_EmployeeShare,
		@HDMF_EmployeeShare,
		@old_PersonalDeduction,
		@PersonalDeduction,
		@old_GrossDeduction,
		@GrossDeduction,
		@old_NetPay,
		@NetPay,
		@old_NetPay1stHalf,
		@NetPay1stHalf,
		@old_NetPay2ndHalf,
		@NetPay2ndHalf,
		@old_DaysHoursWorked,
		@DaysHoursWorked,
		@old_Absences,
		@Absences,
		@old_Undertime,
		@Undertime,
		@old_SalaryRate,
		@SalaryRate,
		@old_RegularOT,
		@RegularOT,
		@old_RestDay,
		@RestDay,
		@old_RestDayOT,
		@RestDayOT,
		@old_SpecialHoliday,
		@SpecialHoliday,
		@old_SpecialHolidayOT,
		@SpecialHolidayOT,
		@old_RegularHoliday,
		@RegularHoliday,
		@old_RegularHolidayOT,
		@RegularHolidayOT,
		@old_RestDaySpecialHoliday,
		@RestDaySpecialHoliday,
		@old_RestDaySpecialHolidayOT,
		@RestDaySpecialHolidayOT,
		@old_RestDayRegularHoliday,
		@RestDayRegularHoliday,
		@old_RestDayRegularHolidayOT,
		@RestDayRegularHolidayOT,
		@old_NightPremium1,
		@NightPremium1,
		@old_NightPremium2,
		@NightPremium2,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PayrollJournal_xpoView_update]
			@XpoIdentityColumn,
			@old_Payroll_ID,
			@Payroll_ID,
			@old_Employee_ID,
			@Employee_ID,
			@old_OfficeCode,
			@OfficeCode,
			@old_JobPositionCode,
			@JobPositionCode,
			@old_GrossSalary,
			@GrossSalary,
			@old_PERA,
			@PERA,
			@old_AdCom,
			@AdCom,
			@old_OtherIncome,
			@OtherIncome,
			@old_ManhourDeduction,
			@ManhourDeduction,
			@old_GrossIncome,
			@GrossIncome,
			@old_ThirteenthMonth,
			@ThirteenthMonth,
			@old_IncomeTaxWithHeld,
			@IncomeTaxWithHeld,
			@old_GSISSS_EmployerShare,
			@GSISSS_EmployerShare,
			@old_GSISSS_EmployeeShare,
			@GSISSS_EmployeeShare,
			@old_ECC,
			@ECC,
			@old_PHIC_EmployerShare,
			@PHIC_EmployerShare,
			@old_PHIC_EmployeeShare,
			@PHIC_EmployeeShare,
			@old_HDMF_EmployerShare,
			@HDMF_EmployerShare,
			@old_HDMF_EmployeeShare,
			@HDMF_EmployeeShare,
			@old_PersonalDeduction,
			@PersonalDeduction,
			@old_GrossDeduction,
			@GrossDeduction,
			@old_NetPay,
			@NetPay,
			@old_NetPay1stHalf,
			@NetPay1stHalf,
			@old_NetPay2ndHalf,
			@NetPay2ndHalf,
			@old_DaysHoursWorked,
			@DaysHoursWorked,
			@old_Absences,
			@Absences,
			@old_Undertime,
			@Undertime,
			@old_SalaryRate,
			@SalaryRate,
			@old_RegularOT,
			@RegularOT,
			@old_RestDay,
			@RestDay,
			@old_RestDayOT,
			@RestDayOT,
			@old_SpecialHoliday,
			@SpecialHoliday,
			@old_SpecialHolidayOT,
			@SpecialHolidayOT,
			@old_RegularHoliday,
			@RegularHoliday,
			@old_RegularHolidayOT,
			@RegularHolidayOT,
			@old_RestDaySpecialHoliday,
			@RestDaySpecialHoliday,
			@old_RestDaySpecialHolidayOT,
			@RestDaySpecialHolidayOT,
			@old_RestDayRegularHoliday,
			@RestDayRegularHoliday,
			@old_RestDayRegularHolidayOT,
			@RestDayRegularHolidayOT,
			@old_NightPremium1,
			@NightPremium1,
			@old_NightPremium2,
			@NightPremium2,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@old_Payroll_ID,
			@Payroll_ID,
			@old_Employee_ID,
			@Employee_ID,
			@old_OfficeCode,
			@OfficeCode,
			@old_JobPositionCode,
			@JobPositionCode,
			@old_GrossSalary,
			@GrossSalary,
			@old_PERA,
			@PERA,
			@old_AdCom,
			@AdCom,
			@old_OtherIncome,
			@OtherIncome,
			@old_ManhourDeduction,
			@ManhourDeduction,
			@old_GrossIncome,
			@GrossIncome,
			@old_ThirteenthMonth,
			@ThirteenthMonth,
			@old_IncomeTaxWithHeld,
			@IncomeTaxWithHeld,
			@old_GSISSS_EmployerShare,
			@GSISSS_EmployerShare,
			@old_GSISSS_EmployeeShare,
			@GSISSS_EmployeeShare,
			@old_ECC,
			@ECC,
			@old_PHIC_EmployerShare,
			@PHIC_EmployerShare,
			@old_PHIC_EmployeeShare,
			@PHIC_EmployeeShare,
			@old_HDMF_EmployerShare,
			@HDMF_EmployerShare,
			@old_HDMF_EmployeeShare,
			@HDMF_EmployeeShare,
			@old_PersonalDeduction,
			@PersonalDeduction,
			@old_GrossDeduction,
			@GrossDeduction,
			@old_NetPay,
			@NetPay,
			@old_NetPay1stHalf,
			@NetPay1stHalf,
			@old_NetPay2ndHalf,
			@NetPay2ndHalf,
			@old_DaysHoursWorked,
			@DaysHoursWorked,
			@old_Absences,
			@Absences,
			@old_Undertime,
			@Undertime,
			@old_SalaryRate,
			@SalaryRate,
			@old_RegularOT,
			@RegularOT,
			@old_RestDay,
			@RestDay,
			@old_RestDayOT,
			@RestDayOT,
			@old_SpecialHoliday,
			@SpecialHoliday,
			@old_SpecialHolidayOT,
			@SpecialHolidayOT,
			@old_RegularHoliday,
			@RegularHoliday,
			@old_RegularHolidayOT,
			@RegularHolidayOT,
			@old_RestDaySpecialHoliday,
			@RestDaySpecialHoliday,
			@old_RestDaySpecialHolidayOT,
			@RestDaySpecialHolidayOT,
			@old_RestDayRegularHoliday,
			@RestDayRegularHoliday,
			@old_RestDayRegularHolidayOT,
			@RestDayRegularHolidayOT,
			@old_NightPremium1,
			@NightPremium1,
			@old_NightPremium2,
			@NightPremium2,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_PayrollJournal_xpoView_delete]
ON [PayrollJournal_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[XpoIdentityColumn],
			[Payroll_ID],
			[Employee_ID],
			[OfficeCode],
			[JobPositionCode],
			[GrossSalary],
			[PERA],
			[AdCom],
			[OtherIncome],
			[ManhourDeduction],
			[GrossIncome],
			[ThirteenthMonth],
			[IncomeTaxWithHeld],
			[GSISSS_EmployerShare],
			[GSISSS_EmployeeShare],
			[ECC],
			[PHIC_EmployerShare],
			[PHIC_EmployeeShare],
			[HDMF_EmployerShare],
			[HDMF_EmployeeShare],
			[PersonalDeduction],
			[GrossDeduction],
			[NetPay],
			[NetPay1stHalf],
			[NetPay2ndHalf],
			[DaysHoursWorked],
			[Absences],
			[Undertime],
			[SalaryRate],
			[RegularOT],
			[RestDay],
			[RestDayOT],
			[SpecialHoliday],
			[SpecialHolidayOT],
			[RegularHoliday],
			[RegularHolidayOT],
			[RestDaySpecialHoliday],
			[RestDaySpecialHolidayOT],
			[RestDayRegularHoliday],
			[RestDayRegularHolidayOT],
			[NightPremium1],
			[NightPremium2],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @Payroll_ID int
	DECLARE @Employee_ID int
	DECLARE @OfficeCode nvarchar(10)
	DECLARE @JobPositionCode int
	DECLARE @GrossSalary money
	DECLARE @PERA money
	DECLARE @AdCom money
	DECLARE @OtherIncome money
	DECLARE @ManhourDeduction money
	DECLARE @GrossIncome money
	DECLARE @ThirteenthMonth money
	DECLARE @IncomeTaxWithHeld money
	DECLARE @GSISSS_EmployerShare money
	DECLARE @GSISSS_EmployeeShare money
	DECLARE @ECC money
	DECLARE @PHIC_EmployerShare money
	DECLARE @PHIC_EmployeeShare money
	DECLARE @HDMF_EmployerShare money
	DECLARE @HDMF_EmployeeShare money
	DECLARE @PersonalDeduction money
	DECLARE @GrossDeduction money
	DECLARE @NetPay money
	DECLARE @NetPay1stHalf money
	DECLARE @NetPay2ndHalf money
	DECLARE @DaysHoursWorked money
	DECLARE @Absences money
	DECLARE @Undertime money
	DECLARE @SalaryRate money
	DECLARE @RegularOT money
	DECLARE @RestDay money
	DECLARE @RestDayOT money
	DECLARE @SpecialHoliday money
	DECLARE @SpecialHolidayOT money
	DECLARE @RegularHoliday money
	DECLARE @RegularHolidayOT money
	DECLARE @RestDaySpecialHoliday money
	DECLARE @RestDaySpecialHolidayOT money
	DECLARE @RestDayRegularHoliday money
	DECLARE @RestDayRegularHolidayOT money
	DECLARE @NightPremium1 money
	DECLARE @NightPremium2 money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@Payroll_ID,
		@Employee_ID,
		@OfficeCode,
		@JobPositionCode,
		@GrossSalary,
		@PERA,
		@AdCom,
		@OtherIncome,
		@ManhourDeduction,
		@GrossIncome,
		@ThirteenthMonth,
		@IncomeTaxWithHeld,
		@GSISSS_EmployerShare,
		@GSISSS_EmployeeShare,
		@ECC,
		@PHIC_EmployerShare,
		@PHIC_EmployeeShare,
		@HDMF_EmployerShare,
		@HDMF_EmployeeShare,
		@PersonalDeduction,
		@GrossDeduction,
		@NetPay,
		@NetPay1stHalf,
		@NetPay2ndHalf,
		@DaysHoursWorked,
		@Absences,
		@Undertime,
		@SalaryRate,
		@RegularOT,
		@RestDay,
		@RestDayOT,
		@SpecialHoliday,
		@SpecialHolidayOT,
		@RegularHoliday,
		@RegularHolidayOT,
		@RestDaySpecialHoliday,
		@RestDaySpecialHolidayOT,
		@RestDayRegularHoliday,
		@RestDayRegularHolidayOT,
		@NightPremium1,
		@NightPremium2,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PayrollJournal_xpoView_delete]
			@XpoIdentityColumn,
			@Payroll_ID,
			@Employee_ID,
			@OfficeCode,
			@JobPositionCode,
			@GrossSalary,
			@PERA,
			@AdCom,
			@OtherIncome,
			@ManhourDeduction,
			@GrossIncome,
			@ThirteenthMonth,
			@IncomeTaxWithHeld,
			@GSISSS_EmployerShare,
			@GSISSS_EmployeeShare,
			@ECC,
			@PHIC_EmployerShare,
			@PHIC_EmployeeShare,
			@HDMF_EmployerShare,
			@HDMF_EmployeeShare,
			@PersonalDeduction,
			@GrossDeduction,
			@NetPay,
			@NetPay1stHalf,
			@NetPay2ndHalf,
			@DaysHoursWorked,
			@Absences,
			@Undertime,
			@SalaryRate,
			@RegularOT,
			@RestDay,
			@RestDayOT,
			@SpecialHoliday,
			@SpecialHolidayOT,
			@RegularHoliday,
			@RegularHolidayOT,
			@RestDaySpecialHoliday,
			@RestDaySpecialHolidayOT,
			@RestDayRegularHoliday,
			@RestDayRegularHolidayOT,
			@NightPremium1,
			@NightPremium2,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@Payroll_ID,
			@Employee_ID,
			@OfficeCode,
			@JobPositionCode,
			@GrossSalary,
			@PERA,
			@AdCom,
			@OtherIncome,
			@ManhourDeduction,
			@GrossIncome,
			@ThirteenthMonth,
			@IncomeTaxWithHeld,
			@GSISSS_EmployerShare,
			@GSISSS_EmployeeShare,
			@ECC,
			@PHIC_EmployerShare,
			@PHIC_EmployeeShare,
			@HDMF_EmployerShare,
			@HDMF_EmployeeShare,
			@PersonalDeduction,
			@GrossDeduction,
			@NetPay,
			@NetPay1stHalf,
			@NetPay2ndHalf,
			@DaysHoursWorked,
			@Absences,
			@Undertime,
			@SalaryRate,
			@RegularOT,
			@RestDay,
			@RestDayOT,
			@SpecialHoliday,
			@SpecialHolidayOT,
			@RegularHoliday,
			@RegularHolidayOT,
			@RestDaySpecialHoliday,
			@RestDaySpecialHolidayOT,
			@RestDayRegularHoliday,
			@RestDayRegularHolidayOT,
			@NightPremium1,
			@NightPremium2,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [PayrollPeriod_xpoView] AS
	SELECT
		[Record_Id],
		[Period],
		[Processed_Flag],
		[Is_Active],
		[OptimisticLockField],
		[GCRecord]
	FROM [PayrollPeriod]
GO
CREATE PROCEDURE [sp_PayrollPeriod_xpoView_insert]
	@Record_Id int,
	@Period datetime,
	@Processed_Flag bit,
	@Is_Active bit,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [PayrollPeriod](
			[Record_Id],
			[Period],
			[Processed_Flag],
			[Is_Active],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@Record_Id,
			@Period,
			@Processed_Flag,
			@Is_Active,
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
CREATE PROCEDURE [sp_PayrollPeriod_xpoView_update]
	@Period datetime,
	@old_Record_Id int,
	@Record_Id int,
	@old_Processed_Flag bit,
	@Processed_Flag bit,
	@old_Is_Active bit,
	@Is_Active bit,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [PayrollPeriod] SET
		[Record_Id]=@Record_Id,
		[Processed_Flag]=@Processed_Flag,
		[Is_Active]=@Is_Active,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[Period] = @Period
GO
CREATE PROCEDURE [sp_PayrollPeriod_xpoView_delete]
	@Period datetime,
	@old_Record_Id int,
	@old_Processed_Flag bit,
	@old_Is_Active bit,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [PayrollPeriod] WHERE
		[Period] = @Period
GO
CREATE TRIGGER [t_PayrollPeriod_xpoView_insert]
ON [PayrollPeriod_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[Record_Id],
			[Period],
			[Processed_Flag],
			[Is_Active],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @Record_Id int
	DECLARE @Period datetime
	DECLARE @Processed_Flag bit
	DECLARE @Is_Active bit
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Record_Id,
		@Period,
		@Processed_Flag,
		@Is_Active,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PayrollPeriod_xpoView_insert]
			@Record_Id,
			@Period,
			@Processed_Flag,
			@Is_Active,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Record_Id,
			@Period,
			@Processed_Flag,
			@Is_Active,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_PayrollPeriod_xpoView_update]
ON [PayrollPeriod_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[Period],
			d.[Record_Id] as [old_Record_Id],
			i.[Record_Id],
			d.[Processed_Flag] as [old_Processed_Flag],
			i.[Processed_Flag],
			d.[Is_Active] as [old_Is_Active],
			i.[Is_Active],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[Period] = d.[Period]
	OPEN @cur
	DECLARE @Period datetime
	DECLARE @old_Record_Id int
	DECLARE @Record_Id int
	DECLARE @old_Processed_Flag bit
	DECLARE @Processed_Flag bit
	DECLARE @old_Is_Active bit
	DECLARE @Is_Active bit
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Period,
		@old_Record_Id,
		@Record_Id,
		@old_Processed_Flag,
		@Processed_Flag,
		@old_Is_Active,
		@Is_Active,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PayrollPeriod_xpoView_update]
			@Period,
			@old_Record_Id,
			@Record_Id,
			@old_Processed_Flag,
			@Processed_Flag,
			@old_Is_Active,
			@Is_Active,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Period,
			@old_Record_Id,
			@Record_Id,
			@old_Processed_Flag,
			@Processed_Flag,
			@old_Is_Active,
			@Is_Active,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_PayrollPeriod_xpoView_delete]
ON [PayrollPeriod_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[Record_Id],
			[Period],
			[Processed_Flag],
			[Is_Active],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @Record_Id int
	DECLARE @Period datetime
	DECLARE @Processed_Flag bit
	DECLARE @Is_Active bit
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Record_Id,
		@Period,
		@Processed_Flag,
		@Is_Active,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PayrollPeriod_xpoView_delete]
			@Period,
			@Record_Id,
			@Processed_Flag,
			@Is_Active,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Record_Id,
			@Period,
			@Processed_Flag,
			@Is_Active,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [PayrollRegister_xpoView] AS
	SELECT
		[PayrollRegister_Id] AS XpoIdentityColumn,
		[Payroll_Id],
		[Employee_Id],
		[Payroll_Item_Id],
		[Amount],
		[OptimisticLockField],
		[GCRecord]
	FROM [PayrollRegister]
GO
CREATE PROCEDURE [sp_PayrollRegister_xpoView_insert]
	@XpoIdentityColumn int OUT,
	@Payroll_Id int,
	@Employee_Id int,
	@Payroll_Item_Id int,
	@Amount money,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [PayrollRegister](
			[Payroll_Id],
			[Employee_Id],
			[Payroll_Item_Id],
			[Amount],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@Payroll_Id,
			@Employee_Id,
			@Payroll_Item_Id,
			@Amount,
			@OptimisticLockField,
			@GCRecord
		);
		SET @XpoIdentityColumn = SCOPE_IDENTITY();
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
CREATE PROCEDURE [sp_PayrollRegister_xpoView_update]
	@PayrollRegister_Id int,
	@old_Payroll_Id int,
	@Payroll_Id int,
	@old_Employee_Id int,
	@Employee_Id int,
	@old_Payroll_Item_Id int,
	@Payroll_Item_Id int,
	@old_Amount money,
	@Amount money,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [PayrollRegister] SET
		[Payroll_Id]=@Payroll_Id,
		[Employee_Id]=@Employee_Id,
		[Payroll_Item_Id]=@Payroll_Item_Id,
		[Amount]=@Amount,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[PayrollRegister_Id] = @PayrollRegister_Id
GO
CREATE PROCEDURE [sp_PayrollRegister_xpoView_delete]
	@PayrollRegister_Id int,
	@old_Payroll_Id int,
	@old_Employee_Id int,
	@old_Payroll_Item_Id int,
	@old_Amount money,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [PayrollRegister] WHERE
		[PayrollRegister_Id] = @PayrollRegister_Id
GO
CREATE TRIGGER [t_PayrollRegister_xpoView_insert]
ON [PayrollRegister_xpoView]
INSTEAD OF INSERT AS
BEGIN
	RAISERROR('Use sp_PayrollRegister_xpoView_insert instead', 16, 1, null);
END
GO
CREATE TRIGGER [t_PayrollRegister_xpoView_update]
ON [PayrollRegister_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[XpoIdentityColumn],
			d.[Payroll_Id] as [old_Payroll_Id],
			i.[Payroll_Id],
			d.[Employee_Id] as [old_Employee_Id],
			i.[Employee_Id],
			d.[Payroll_Item_Id] as [old_Payroll_Item_Id],
			i.[Payroll_Item_Id],
			d.[Amount] as [old_Amount],
			i.[Amount],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[XpoIdentityColumn] = d.[XpoIdentityColumn]
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @old_Payroll_Id int
	DECLARE @Payroll_Id int
	DECLARE @old_Employee_Id int
	DECLARE @Employee_Id int
	DECLARE @old_Payroll_Item_Id int
	DECLARE @Payroll_Item_Id int
	DECLARE @old_Amount money
	DECLARE @Amount money
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@old_Payroll_Id,
		@Payroll_Id,
		@old_Employee_Id,
		@Employee_Id,
		@old_Payroll_Item_Id,
		@Payroll_Item_Id,
		@old_Amount,
		@Amount,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PayrollRegister_xpoView_update]
			@XpoIdentityColumn,
			@old_Payroll_Id,
			@Payroll_Id,
			@old_Employee_Id,
			@Employee_Id,
			@old_Payroll_Item_Id,
			@Payroll_Item_Id,
			@old_Amount,
			@Amount,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@old_Payroll_Id,
			@Payroll_Id,
			@old_Employee_Id,
			@Employee_Id,
			@old_Payroll_Item_Id,
			@Payroll_Item_Id,
			@old_Amount,
			@Amount,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_PayrollRegister_xpoView_delete]
ON [PayrollRegister_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[XpoIdentityColumn],
			[Payroll_Id],
			[Employee_Id],
			[Payroll_Item_Id],
			[Amount],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @Payroll_Id int
	DECLARE @Employee_Id int
	DECLARE @Payroll_Item_Id int
	DECLARE @Amount money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@Payroll_Id,
		@Employee_Id,
		@Payroll_Item_Id,
		@Amount,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PayrollRegister_xpoView_delete]
			@XpoIdentityColumn,
			@Payroll_Id,
			@Employee_Id,
			@Payroll_Item_Id,
			@Amount,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@Payroll_Id,
			@Employee_Id,
			@Payroll_Item_Id,
			@Amount,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [PayrollReport_xpoView] AS
	SELECT
		[ReportTitle],
		[ReportPath],
		[IsActive],
		[SortOrder],
		[ReportId] AS XpoIdentityColumn,
		[IsDataSourceRemote],
		[FilterExpression],
		[IsReportRegular],
		[OptimisticLockField],
		[GCRecord]
	FROM [PayrollReport]
GO
CREATE PROCEDURE [sp_PayrollReport_xpoView_insert]
	@ReportTitle nvarchar(50),
	@ReportPath nvarchar(300),
	@IsActive bit,
	@SortOrder tinyint,
	@XpoIdentityColumn int OUT,
	@IsDataSourceRemote bit,
	@FilterExpression nvarchar(100),
	@IsReportRegular bit,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [PayrollReport](
			[ReportTitle],
			[ReportPath],
			[IsActive],
			[SortOrder],
			[IsDataSourceRemote],
			[FilterExpression],
			[IsReportRegular],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@ReportTitle,
			@ReportPath,
			@IsActive,
			@SortOrder,
			@IsDataSourceRemote,
			@FilterExpression,
			@IsReportRegular,
			@OptimisticLockField,
			@GCRecord
		);
		SET @XpoIdentityColumn = SCOPE_IDENTITY();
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
CREATE PROCEDURE [sp_PayrollReport_xpoView_update]
	@ReportId int,
	@old_ReportTitle nvarchar(50),
	@ReportTitle nvarchar(50),
	@old_ReportPath nvarchar(300),
	@ReportPath nvarchar(300),
	@old_IsActive bit,
	@IsActive bit,
	@old_SortOrder tinyint,
	@SortOrder tinyint,
	@old_IsDataSourceRemote bit,
	@IsDataSourceRemote bit,
	@old_FilterExpression nvarchar(100),
	@FilterExpression nvarchar(100),
	@old_IsReportRegular bit,
	@IsReportRegular bit,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [PayrollReport] SET
		[ReportTitle]=@ReportTitle,
		[ReportPath]=@ReportPath,
		[IsActive]=@IsActive,
		[SortOrder]=@SortOrder,
		[IsDataSourceRemote]=@IsDataSourceRemote,
		[FilterExpression]=@FilterExpression,
		[IsReportRegular]=@IsReportRegular,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[ReportId] = @ReportId
GO
CREATE PROCEDURE [sp_PayrollReport_xpoView_delete]
	@ReportId int,
	@old_ReportTitle nvarchar(50),
	@old_ReportPath nvarchar(300),
	@old_IsActive bit,
	@old_SortOrder tinyint,
	@old_IsDataSourceRemote bit,
	@old_FilterExpression nvarchar(100),
	@old_IsReportRegular bit,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [PayrollReport] WHERE
		[ReportId] = @ReportId
GO
CREATE TRIGGER [t_PayrollReport_xpoView_insert]
ON [PayrollReport_xpoView]
INSTEAD OF INSERT AS
BEGIN
	RAISERROR('Use sp_PayrollReport_xpoView_insert instead', 16, 1, null);
END
GO
CREATE TRIGGER [t_PayrollReport_xpoView_update]
ON [PayrollReport_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[XpoIdentityColumn],
			d.[ReportTitle] as [old_ReportTitle],
			i.[ReportTitle],
			d.[ReportPath] as [old_ReportPath],
			i.[ReportPath],
			d.[IsActive] as [old_IsActive],
			i.[IsActive],
			d.[SortOrder] as [old_SortOrder],
			i.[SortOrder],
			d.[IsDataSourceRemote] as [old_IsDataSourceRemote],
			i.[IsDataSourceRemote],
			d.[FilterExpression] as [old_FilterExpression],
			i.[FilterExpression],
			d.[IsReportRegular] as [old_IsReportRegular],
			i.[IsReportRegular],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[XpoIdentityColumn] = d.[XpoIdentityColumn]
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @old_ReportTitle nvarchar(50)
	DECLARE @ReportTitle nvarchar(50)
	DECLARE @old_ReportPath nvarchar(300)
	DECLARE @ReportPath nvarchar(300)
	DECLARE @old_IsActive bit
	DECLARE @IsActive bit
	DECLARE @old_SortOrder tinyint
	DECLARE @SortOrder tinyint
	DECLARE @old_IsDataSourceRemote bit
	DECLARE @IsDataSourceRemote bit
	DECLARE @old_FilterExpression nvarchar(100)
	DECLARE @FilterExpression nvarchar(100)
	DECLARE @old_IsReportRegular bit
	DECLARE @IsReportRegular bit
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@old_ReportTitle,
		@ReportTitle,
		@old_ReportPath,
		@ReportPath,
		@old_IsActive,
		@IsActive,
		@old_SortOrder,
		@SortOrder,
		@old_IsDataSourceRemote,
		@IsDataSourceRemote,
		@old_FilterExpression,
		@FilterExpression,
		@old_IsReportRegular,
		@IsReportRegular,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PayrollReport_xpoView_update]
			@XpoIdentityColumn,
			@old_ReportTitle,
			@ReportTitle,
			@old_ReportPath,
			@ReportPath,
			@old_IsActive,
			@IsActive,
			@old_SortOrder,
			@SortOrder,
			@old_IsDataSourceRemote,
			@IsDataSourceRemote,
			@old_FilterExpression,
			@FilterExpression,
			@old_IsReportRegular,
			@IsReportRegular,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@old_ReportTitle,
			@ReportTitle,
			@old_ReportPath,
			@ReportPath,
			@old_IsActive,
			@IsActive,
			@old_SortOrder,
			@SortOrder,
			@old_IsDataSourceRemote,
			@IsDataSourceRemote,
			@old_FilterExpression,
			@FilterExpression,
			@old_IsReportRegular,
			@IsReportRegular,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_PayrollReport_xpoView_delete]
ON [PayrollReport_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[ReportTitle],
			[ReportPath],
			[IsActive],
			[SortOrder],
			[XpoIdentityColumn],
			[IsDataSourceRemote],
			[FilterExpression],
			[IsReportRegular],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @ReportTitle nvarchar(50)
	DECLARE @ReportPath nvarchar(300)
	DECLARE @IsActive bit
	DECLARE @SortOrder tinyint
	DECLARE @XpoIdentityColumn int
	DECLARE @IsDataSourceRemote bit
	DECLARE @FilterExpression nvarchar(100)
	DECLARE @IsReportRegular bit
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@ReportTitle,
		@ReportPath,
		@IsActive,
		@SortOrder,
		@XpoIdentityColumn,
		@IsDataSourceRemote,
		@FilterExpression,
		@IsReportRegular,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PayrollReport_xpoView_delete]
			@XpoIdentityColumn,
			@ReportTitle,
			@ReportPath,
			@IsActive,
			@SortOrder,
			@IsDataSourceRemote,
			@FilterExpression,
			@IsReportRegular,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@ReportTitle,
			@ReportPath,
			@IsActive,
			@SortOrder,
			@XpoIdentityColumn,
			@IsDataSourceRemote,
			@FilterExpression,
			@IsReportRegular,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [PayrollSession_xpoView] AS
	SELECT
		[Payroll_Id] AS XpoIdentityColumn,
		[StartDate],
		[EndDate],
		[PayDate],
		[Period],
		[OfficeCode],
		[Payroll_Description],
		[Process_Flag],
		[IsPayrollSpecial],
		[Is1stHalf],
		[Is2ndHalf],
		[OptimisticLockField],
		[GCRecord]
	FROM [PayrollSession]
GO
CREATE PROCEDURE [sp_PayrollSession_xpoView_insert]
	@XpoIdentityColumn int OUT,
	@StartDate datetime,
	@EndDate datetime,
	@PayDate datetime,
	@Period datetime,
	@OfficeCode nvarchar(10),
	@Payroll_Description nvarchar(100),
	@Process_Flag bit,
	@IsPayrollSpecial bit,
	@Is1stHalf bit,
	@Is2ndHalf bit,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [PayrollSession](
			[StartDate],
			[EndDate],
			[PayDate],
			[Period],
			[OfficeCode],
			[Payroll_Description],
			[Process_Flag],
			[IsPayrollSpecial],
			[Is1stHalf],
			[Is2ndHalf],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@StartDate,
			@EndDate,
			@PayDate,
			@Period,
			@OfficeCode,
			@Payroll_Description,
			@Process_Flag,
			@IsPayrollSpecial,
			@Is1stHalf,
			@Is2ndHalf,
			@OptimisticLockField,
			@GCRecord
		);
		SET @XpoIdentityColumn = SCOPE_IDENTITY();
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
CREATE PROCEDURE [sp_PayrollSession_xpoView_update]
	@Payroll_Id int,
	@old_StartDate datetime,
	@StartDate datetime,
	@old_EndDate datetime,
	@EndDate datetime,
	@old_PayDate datetime,
	@PayDate datetime,
	@old_Period datetime,
	@Period datetime,
	@old_OfficeCode nvarchar(10),
	@OfficeCode nvarchar(10),
	@old_Payroll_Description nvarchar(100),
	@Payroll_Description nvarchar(100),
	@old_Process_Flag bit,
	@Process_Flag bit,
	@old_IsPayrollSpecial bit,
	@IsPayrollSpecial bit,
	@old_Is1stHalf bit,
	@Is1stHalf bit,
	@old_Is2ndHalf bit,
	@Is2ndHalf bit,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [PayrollSession] SET
		[StartDate]=@StartDate,
		[EndDate]=@EndDate,
		[PayDate]=@PayDate,
		[Period]=@Period,
		[OfficeCode]=@OfficeCode,
		[Payroll_Description]=@Payroll_Description,
		[Process_Flag]=@Process_Flag,
		[IsPayrollSpecial]=@IsPayrollSpecial,
		[Is1stHalf]=@Is1stHalf,
		[Is2ndHalf]=@Is2ndHalf,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[Payroll_Id] = @Payroll_Id
GO
CREATE PROCEDURE [sp_PayrollSession_xpoView_delete]
	@Payroll_Id int,
	@old_StartDate datetime,
	@old_EndDate datetime,
	@old_PayDate datetime,
	@old_Period datetime,
	@old_OfficeCode nvarchar(10),
	@old_Payroll_Description nvarchar(100),
	@old_Process_Flag bit,
	@old_IsPayrollSpecial bit,
	@old_Is1stHalf bit,
	@old_Is2ndHalf bit,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [PayrollSession] WHERE
		[Payroll_Id] = @Payroll_Id
GO
CREATE TRIGGER [t_PayrollSession_xpoView_insert]
ON [PayrollSession_xpoView]
INSTEAD OF INSERT AS
BEGIN
	RAISERROR('Use sp_PayrollSession_xpoView_insert instead', 16, 1, null);
END
GO
CREATE TRIGGER [t_PayrollSession_xpoView_update]
ON [PayrollSession_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[XpoIdentityColumn],
			d.[StartDate] as [old_StartDate],
			i.[StartDate],
			d.[EndDate] as [old_EndDate],
			i.[EndDate],
			d.[PayDate] as [old_PayDate],
			i.[PayDate],
			d.[Period] as [old_Period],
			i.[Period],
			d.[OfficeCode] as [old_OfficeCode],
			i.[OfficeCode],
			d.[Payroll_Description] as [old_Payroll_Description],
			i.[Payroll_Description],
			d.[Process_Flag] as [old_Process_Flag],
			i.[Process_Flag],
			d.[IsPayrollSpecial] as [old_IsPayrollSpecial],
			i.[IsPayrollSpecial],
			d.[Is1stHalf] as [old_Is1stHalf],
			i.[Is1stHalf],
			d.[Is2ndHalf] as [old_Is2ndHalf],
			i.[Is2ndHalf],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[XpoIdentityColumn] = d.[XpoIdentityColumn]
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @old_StartDate datetime
	DECLARE @StartDate datetime
	DECLARE @old_EndDate datetime
	DECLARE @EndDate datetime
	DECLARE @old_PayDate datetime
	DECLARE @PayDate datetime
	DECLARE @old_Period datetime
	DECLARE @Period datetime
	DECLARE @old_OfficeCode nvarchar(10)
	DECLARE @OfficeCode nvarchar(10)
	DECLARE @old_Payroll_Description nvarchar(100)
	DECLARE @Payroll_Description nvarchar(100)
	DECLARE @old_Process_Flag bit
	DECLARE @Process_Flag bit
	DECLARE @old_IsPayrollSpecial bit
	DECLARE @IsPayrollSpecial bit
	DECLARE @old_Is1stHalf bit
	DECLARE @Is1stHalf bit
	DECLARE @old_Is2ndHalf bit
	DECLARE @Is2ndHalf bit
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@old_StartDate,
		@StartDate,
		@old_EndDate,
		@EndDate,
		@old_PayDate,
		@PayDate,
		@old_Period,
		@Period,
		@old_OfficeCode,
		@OfficeCode,
		@old_Payroll_Description,
		@Payroll_Description,
		@old_Process_Flag,
		@Process_Flag,
		@old_IsPayrollSpecial,
		@IsPayrollSpecial,
		@old_Is1stHalf,
		@Is1stHalf,
		@old_Is2ndHalf,
		@Is2ndHalf,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PayrollSession_xpoView_update]
			@XpoIdentityColumn,
			@old_StartDate,
			@StartDate,
			@old_EndDate,
			@EndDate,
			@old_PayDate,
			@PayDate,
			@old_Period,
			@Period,
			@old_OfficeCode,
			@OfficeCode,
			@old_Payroll_Description,
			@Payroll_Description,
			@old_Process_Flag,
			@Process_Flag,
			@old_IsPayrollSpecial,
			@IsPayrollSpecial,
			@old_Is1stHalf,
			@Is1stHalf,
			@old_Is2ndHalf,
			@Is2ndHalf,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@old_StartDate,
			@StartDate,
			@old_EndDate,
			@EndDate,
			@old_PayDate,
			@PayDate,
			@old_Period,
			@Period,
			@old_OfficeCode,
			@OfficeCode,
			@old_Payroll_Description,
			@Payroll_Description,
			@old_Process_Flag,
			@Process_Flag,
			@old_IsPayrollSpecial,
			@IsPayrollSpecial,
			@old_Is1stHalf,
			@Is1stHalf,
			@old_Is2ndHalf,
			@Is2ndHalf,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_PayrollSession_xpoView_delete]
ON [PayrollSession_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[XpoIdentityColumn],
			[StartDate],
			[EndDate],
			[PayDate],
			[Period],
			[OfficeCode],
			[Payroll_Description],
			[Process_Flag],
			[IsPayrollSpecial],
			[Is1stHalf],
			[Is2ndHalf],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @StartDate datetime
	DECLARE @EndDate datetime
	DECLARE @PayDate datetime
	DECLARE @Period datetime
	DECLARE @OfficeCode nvarchar(10)
	DECLARE @Payroll_Description nvarchar(100)
	DECLARE @Process_Flag bit
	DECLARE @IsPayrollSpecial bit
	DECLARE @Is1stHalf bit
	DECLARE @Is2ndHalf bit
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@StartDate,
		@EndDate,
		@PayDate,
		@Period,
		@OfficeCode,
		@Payroll_Description,
		@Process_Flag,
		@IsPayrollSpecial,
		@Is1stHalf,
		@Is2ndHalf,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PayrollSession_xpoView_delete]
			@XpoIdentityColumn,
			@StartDate,
			@EndDate,
			@PayDate,
			@Period,
			@OfficeCode,
			@Payroll_Description,
			@Process_Flag,
			@IsPayrollSpecial,
			@Is1stHalf,
			@Is2ndHalf,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@StartDate,
			@EndDate,
			@PayDate,
			@Period,
			@OfficeCode,
			@Payroll_Description,
			@Process_Flag,
			@IsPayrollSpecial,
			@Is1stHalf,
			@Is2ndHalf,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [PayrollTransaction_xpoView] AS
	SELECT
		[ActionId] AS XpoIdentityColumn,
		[Description],
		[OptimisticLockField],
		[GCRecord]
	FROM [PayrollTransaction]
GO
CREATE PROCEDURE [sp_PayrollTransaction_xpoView_insert]
	@XpoIdentityColumn int OUT,
	@Description nvarchar(50),
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [PayrollTransaction](
			[Description],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@Description,
			@OptimisticLockField,
			@GCRecord
		);
		SET @XpoIdentityColumn = SCOPE_IDENTITY();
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
CREATE PROCEDURE [sp_PayrollTransaction_xpoView_update]
	@ActionId int,
	@old_Description nvarchar(50),
	@Description nvarchar(50),
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [PayrollTransaction] SET
		[Description]=@Description,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[ActionId] = @ActionId
GO
CREATE PROCEDURE [sp_PayrollTransaction_xpoView_delete]
	@ActionId int,
	@old_Description nvarchar(50),
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [PayrollTransaction] WHERE
		[ActionId] = @ActionId
GO
CREATE TRIGGER [t_PayrollTransaction_xpoView_insert]
ON [PayrollTransaction_xpoView]
INSTEAD OF INSERT AS
BEGIN
	RAISERROR('Use sp_PayrollTransaction_xpoView_insert instead', 16, 1, null);
END
GO
CREATE TRIGGER [t_PayrollTransaction_xpoView_update]
ON [PayrollTransaction_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[XpoIdentityColumn],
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
				i.[XpoIdentityColumn] = d.[XpoIdentityColumn]
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @old_Description nvarchar(50)
	DECLARE @Description nvarchar(50)
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@old_Description,
		@Description,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PayrollTransaction_xpoView_update]
			@XpoIdentityColumn,
			@old_Description,
			@Description,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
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
CREATE TRIGGER [t_PayrollTransaction_xpoView_delete]
ON [PayrollTransaction_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[XpoIdentityColumn],
			[Description],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @Description nvarchar(50)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@Description,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PayrollTransaction_xpoView_delete]
			@XpoIdentityColumn,
			@Description,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@Description,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [PayType_xpoView] AS
	SELECT
		[PayType],
		[Description],
		[OptimisticLockField],
		[GCRecord]
	FROM [PayType]
GO
CREATE PROCEDURE [sp_PayType_xpoView_insert]
	@PayType nvarchar(15),
	@Description nvarchar(50),
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [PayType](
			[PayType],
			[Description],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@PayType,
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
CREATE PROCEDURE [sp_PayType_xpoView_update]
	@PayType nvarchar(15),
	@old_Description nvarchar(50),
	@Description nvarchar(50),
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [PayType] SET
		[Description]=@Description,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[PayType] = @PayType
GO
CREATE PROCEDURE [sp_PayType_xpoView_delete]
	@PayType nvarchar(15),
	@old_Description nvarchar(50),
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [PayType] WHERE
		[PayType] = @PayType
GO
CREATE TRIGGER [t_PayType_xpoView_insert]
ON [PayType_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[PayType],
			[Description],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @PayType nvarchar(15)
	DECLARE @Description nvarchar(50)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@PayType,
		@Description,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PayType_xpoView_insert]
			@PayType,
			@Description,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@PayType,
			@Description,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_PayType_xpoView_update]
ON [PayType_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[PayType],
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
				i.[PayType] = d.[PayType]
	OPEN @cur
	DECLARE @PayType nvarchar(15)
	DECLARE @old_Description nvarchar(50)
	DECLARE @Description nvarchar(50)
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@PayType,
		@old_Description,
		@Description,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PayType_xpoView_update]
			@PayType,
			@old_Description,
			@Description,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@PayType,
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
CREATE TRIGGER [t_PayType_xpoView_delete]
ON [PayType_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[PayType],
			[Description],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @PayType nvarchar(15)
	DECLARE @Description nvarchar(50)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@PayType,
		@Description,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PayType_xpoView_delete]
			@PayType,
			@Description,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@PayType,
			@Description,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [PersonalServicesExpense_xpoView] AS
	SELECT
		[Expense_Id] AS XpoIdentityColumn,
		[Payroll_Id],
		[AccountCode],
		[AccountId],
		[Amount],
		[OptimisticLockField],
		[GCRecord]
	FROM [PersonalServicesExpense]
GO
CREATE PROCEDURE [sp_PersonalServicesExpense_xpoView_insert]
	@XpoIdentityColumn int OUT,
	@Payroll_Id int,
	@AccountCode nvarchar(3),
	@AccountId int,
	@Amount money,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [PersonalServicesExpense](
			[Payroll_Id],
			[AccountCode],
			[AccountId],
			[Amount],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@Payroll_Id,
			@AccountCode,
			@AccountId,
			@Amount,
			@OptimisticLockField,
			@GCRecord
		);
		SET @XpoIdentityColumn = SCOPE_IDENTITY();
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
CREATE PROCEDURE [sp_PersonalServicesExpense_xpoView_update]
	@Expense_Id int,
	@old_Payroll_Id int,
	@Payroll_Id int,
	@old_AccountCode nvarchar(3),
	@AccountCode nvarchar(3),
	@old_AccountId int,
	@AccountId int,
	@old_Amount money,
	@Amount money,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [PersonalServicesExpense] SET
		[Payroll_Id]=@Payroll_Id,
		[AccountCode]=@AccountCode,
		[AccountId]=@AccountId,
		[Amount]=@Amount,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[Expense_Id] = @Expense_Id
GO
CREATE PROCEDURE [sp_PersonalServicesExpense_xpoView_delete]
	@Expense_Id int,
	@old_Payroll_Id int,
	@old_AccountCode nvarchar(3),
	@old_AccountId int,
	@old_Amount money,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [PersonalServicesExpense] WHERE
		[Expense_Id] = @Expense_Id
GO
CREATE TRIGGER [t_PersonalServicesExpense_xpoView_insert]
ON [PersonalServicesExpense_xpoView]
INSTEAD OF INSERT AS
BEGIN
	RAISERROR('Use sp_PersonalServicesExpense_xpoView_insert instead', 16, 1, null);
END
GO
CREATE TRIGGER [t_PersonalServicesExpense_xpoView_update]
ON [PersonalServicesExpense_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[XpoIdentityColumn],
			d.[Payroll_Id] as [old_Payroll_Id],
			i.[Payroll_Id],
			d.[AccountCode] as [old_AccountCode],
			i.[AccountCode],
			d.[AccountId] as [old_AccountId],
			i.[AccountId],
			d.[Amount] as [old_Amount],
			i.[Amount],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[XpoIdentityColumn] = d.[XpoIdentityColumn]
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @old_Payroll_Id int
	DECLARE @Payroll_Id int
	DECLARE @old_AccountCode nvarchar(3)
	DECLARE @AccountCode nvarchar(3)
	DECLARE @old_AccountId int
	DECLARE @AccountId int
	DECLARE @old_Amount money
	DECLARE @Amount money
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@old_Payroll_Id,
		@Payroll_Id,
		@old_AccountCode,
		@AccountCode,
		@old_AccountId,
		@AccountId,
		@old_Amount,
		@Amount,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PersonalServicesExpense_xpoView_update]
			@XpoIdentityColumn,
			@old_Payroll_Id,
			@Payroll_Id,
			@old_AccountCode,
			@AccountCode,
			@old_AccountId,
			@AccountId,
			@old_Amount,
			@Amount,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@old_Payroll_Id,
			@Payroll_Id,
			@old_AccountCode,
			@AccountCode,
			@old_AccountId,
			@AccountId,
			@old_Amount,
			@Amount,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_PersonalServicesExpense_xpoView_delete]
ON [PersonalServicesExpense_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[XpoIdentityColumn],
			[Payroll_Id],
			[AccountCode],
			[AccountId],
			[Amount],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @Payroll_Id int
	DECLARE @AccountCode nvarchar(3)
	DECLARE @AccountId int
	DECLARE @Amount money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@Payroll_Id,
		@AccountCode,
		@AccountId,
		@Amount,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PersonalServicesExpense_xpoView_delete]
			@XpoIdentityColumn,
			@Payroll_Id,
			@AccountCode,
			@AccountId,
			@Amount,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@Payroll_Id,
			@AccountCode,
			@AccountId,
			@Amount,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [PhilHealth_xpoView] AS
	SELECT
		[MinimumSalary],
		[MaximumSalary],
		[RecordId],
		[Salary],
		[EmployerShare],
		[EmployeeShare],
		[OptimisticLockField],
		[GCRecord]
	FROM [PhilHealth]
GO
CREATE PROCEDURE [sp_PhilHealth_xpoView_insert]
	@MinimumSalary money,
	@MaximumSalary money,
	@RecordId int,
	@Salary money,
	@EmployerShare money,
	@EmployeeShare money,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [PhilHealth](
			[MinimumSalary],
			[MaximumSalary],
			[RecordId],
			[Salary],
			[EmployerShare],
			[EmployeeShare],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@MinimumSalary,
			@MaximumSalary,
			@RecordId,
			@Salary,
			@EmployerShare,
			@EmployeeShare,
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
CREATE PROCEDURE [sp_PhilHealth_xpoView_update]
	@MinimumSalary money,
	@MaximumSalary money,
	@old_RecordId int,
	@RecordId int,
	@old_Salary money,
	@Salary money,
	@old_EmployerShare money,
	@EmployerShare money,
	@old_EmployeeShare money,
	@EmployeeShare money,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [PhilHealth] SET
		[RecordId]=@RecordId,
		[Salary]=@Salary,
		[EmployerShare]=@EmployerShare,
		[EmployeeShare]=@EmployeeShare,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[MinimumSalary] = @MinimumSalary AND
		[MaximumSalary] = @MaximumSalary
GO
CREATE PROCEDURE [sp_PhilHealth_xpoView_delete]
	@MinimumSalary money,
	@MaximumSalary money,
	@old_RecordId int,
	@old_Salary money,
	@old_EmployerShare money,
	@old_EmployeeShare money,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [PhilHealth] WHERE
		[MinimumSalary] = @MinimumSalary AND
		[MaximumSalary] = @MaximumSalary
GO
CREATE TRIGGER [t_PhilHealth_xpoView_insert]
ON [PhilHealth_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[MinimumSalary],
			[MaximumSalary],
			[RecordId],
			[Salary],
			[EmployerShare],
			[EmployeeShare],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @MinimumSalary money
	DECLARE @MaximumSalary money
	DECLARE @RecordId int
	DECLARE @Salary money
	DECLARE @EmployerShare money
	DECLARE @EmployeeShare money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@MinimumSalary,
		@MaximumSalary,
		@RecordId,
		@Salary,
		@EmployerShare,
		@EmployeeShare,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PhilHealth_xpoView_insert]
			@MinimumSalary,
			@MaximumSalary,
			@RecordId,
			@Salary,
			@EmployerShare,
			@EmployeeShare,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@MinimumSalary,
			@MaximumSalary,
			@RecordId,
			@Salary,
			@EmployerShare,
			@EmployeeShare,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_PhilHealth_xpoView_update]
ON [PhilHealth_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[MinimumSalary],
			i.[MaximumSalary],
			d.[RecordId] as [old_RecordId],
			i.[RecordId],
			d.[Salary] as [old_Salary],
			i.[Salary],
			d.[EmployerShare] as [old_EmployerShare],
			i.[EmployerShare],
			d.[EmployeeShare] as [old_EmployeeShare],
			i.[EmployeeShare],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[MinimumSalary] = d.[MinimumSalary] AND
				i.[MaximumSalary] = d.[MaximumSalary]
	OPEN @cur
	DECLARE @MinimumSalary money
	DECLARE @MaximumSalary money
	DECLARE @old_RecordId int
	DECLARE @RecordId int
	DECLARE @old_Salary money
	DECLARE @Salary money
	DECLARE @old_EmployerShare money
	DECLARE @EmployerShare money
	DECLARE @old_EmployeeShare money
	DECLARE @EmployeeShare money
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@MinimumSalary,
		@MaximumSalary,
		@old_RecordId,
		@RecordId,
		@old_Salary,
		@Salary,
		@old_EmployerShare,
		@EmployerShare,
		@old_EmployeeShare,
		@EmployeeShare,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PhilHealth_xpoView_update]
			@MinimumSalary,
			@MaximumSalary,
			@old_RecordId,
			@RecordId,
			@old_Salary,
			@Salary,
			@old_EmployerShare,
			@EmployerShare,
			@old_EmployeeShare,
			@EmployeeShare,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@MinimumSalary,
			@MaximumSalary,
			@old_RecordId,
			@RecordId,
			@old_Salary,
			@Salary,
			@old_EmployerShare,
			@EmployerShare,
			@old_EmployeeShare,
			@EmployeeShare,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_PhilHealth_xpoView_delete]
ON [PhilHealth_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[MinimumSalary],
			[MaximumSalary],
			[RecordId],
			[Salary],
			[EmployerShare],
			[EmployeeShare],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @MinimumSalary money
	DECLARE @MaximumSalary money
	DECLARE @RecordId int
	DECLARE @Salary money
	DECLARE @EmployerShare money
	DECLARE @EmployeeShare money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@MinimumSalary,
		@MaximumSalary,
		@RecordId,
		@Salary,
		@EmployerShare,
		@EmployeeShare,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PhilHealth_xpoView_delete]
			@MinimumSalary,
			@MaximumSalary,
			@RecordId,
			@Salary,
			@EmployerShare,
			@EmployeeShare,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@MinimumSalary,
			@MaximumSalary,
			@RecordId,
			@Salary,
			@EmployerShare,
			@EmployeeShare,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [SSS_xpoView] AS
	SELECT
		[MinimumSalary],
		[MaximumSalary],
		[Record_Id],
		[EmployerShare],
		[EmployeeShare],
		[EmployeesCompensationShare],
		[ProvidentFund],
		[ProvidentEmployerShare],
		[ProvidentEmployeeShare],
		[RecordId],
		[SalaryCredit],
		[OptimisticLockField],
		[GCRecord]
	FROM [SSS]
GO
CREATE PROCEDURE [sp_SSS_xpoView_insert]
	@MinimumSalary money,
	@MaximumSalary money,
	@Record_Id int,
	@EmployerShare money,
	@EmployeeShare money,
	@EmployeesCompensationShare money,
	@ProvidentFund money,
	@ProvidentEmployerShare money,
	@ProvidentEmployeeShare money,
	@RecordId int,
	@SalaryCredit money,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [SSS](
			[MinimumSalary],
			[MaximumSalary],
			[Record_Id],
			[EmployerShare],
			[EmployeeShare],
			[EmployeesCompensationShare],
			[ProvidentFund],
			[ProvidentEmployerShare],
			[ProvidentEmployeeShare],
			[RecordId],
			[SalaryCredit],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@MinimumSalary,
			@MaximumSalary,
			@Record_Id,
			@EmployerShare,
			@EmployeeShare,
			@EmployeesCompensationShare,
			@ProvidentFund,
			@ProvidentEmployerShare,
			@ProvidentEmployeeShare,
			@RecordId,
			@SalaryCredit,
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
CREATE PROCEDURE [sp_SSS_xpoView_update]
	@MinimumSalary money,
	@MaximumSalary money,
	@old_Record_Id int,
	@Record_Id int,
	@old_EmployerShare money,
	@EmployerShare money,
	@old_EmployeeShare money,
	@EmployeeShare money,
	@old_EmployeesCompensationShare money,
	@EmployeesCompensationShare money,
	@old_ProvidentFund money,
	@ProvidentFund money,
	@old_ProvidentEmployerShare money,
	@ProvidentEmployerShare money,
	@old_ProvidentEmployeeShare money,
	@ProvidentEmployeeShare money,
	@old_RecordId int,
	@RecordId int,
	@old_SalaryCredit money,
	@SalaryCredit money,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [SSS] SET
		[Record_Id]=@Record_Id,
		[EmployerShare]=@EmployerShare,
		[EmployeeShare]=@EmployeeShare,
		[EmployeesCompensationShare]=@EmployeesCompensationShare,
		[ProvidentFund]=@ProvidentFund,
		[ProvidentEmployerShare]=@ProvidentEmployerShare,
		[ProvidentEmployeeShare]=@ProvidentEmployeeShare,
		[RecordId]=@RecordId,
		[SalaryCredit]=@SalaryCredit,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[MinimumSalary] = @MinimumSalary AND
		[MaximumSalary] = @MaximumSalary
GO
CREATE PROCEDURE [sp_SSS_xpoView_delete]
	@MinimumSalary money,
	@MaximumSalary money,
	@old_Record_Id int,
	@old_EmployerShare money,
	@old_EmployeeShare money,
	@old_EmployeesCompensationShare money,
	@old_ProvidentFund money,
	@old_ProvidentEmployerShare money,
	@old_ProvidentEmployeeShare money,
	@old_RecordId int,
	@old_SalaryCredit money,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [SSS] WHERE
		[MinimumSalary] = @MinimumSalary AND
		[MaximumSalary] = @MaximumSalary
GO
CREATE TRIGGER [t_SSS_xpoView_insert]
ON [SSS_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[MinimumSalary],
			[MaximumSalary],
			[Record_Id],
			[EmployerShare],
			[EmployeeShare],
			[EmployeesCompensationShare],
			[ProvidentFund],
			[ProvidentEmployerShare],
			[ProvidentEmployeeShare],
			[RecordId],
			[SalaryCredit],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @MinimumSalary money
	DECLARE @MaximumSalary money
	DECLARE @Record_Id int
	DECLARE @EmployerShare money
	DECLARE @EmployeeShare money
	DECLARE @EmployeesCompensationShare money
	DECLARE @ProvidentFund money
	DECLARE @ProvidentEmployerShare money
	DECLARE @ProvidentEmployeeShare money
	DECLARE @RecordId int
	DECLARE @SalaryCredit money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@MinimumSalary,
		@MaximumSalary,
		@Record_Id,
		@EmployerShare,
		@EmployeeShare,
		@EmployeesCompensationShare,
		@ProvidentFund,
		@ProvidentEmployerShare,
		@ProvidentEmployeeShare,
		@RecordId,
		@SalaryCredit,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_SSS_xpoView_insert]
			@MinimumSalary,
			@MaximumSalary,
			@Record_Id,
			@EmployerShare,
			@EmployeeShare,
			@EmployeesCompensationShare,
			@ProvidentFund,
			@ProvidentEmployerShare,
			@ProvidentEmployeeShare,
			@RecordId,
			@SalaryCredit,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@MinimumSalary,
			@MaximumSalary,
			@Record_Id,
			@EmployerShare,
			@EmployeeShare,
			@EmployeesCompensationShare,
			@ProvidentFund,
			@ProvidentEmployerShare,
			@ProvidentEmployeeShare,
			@RecordId,
			@SalaryCredit,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_SSS_xpoView_update]
ON [SSS_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[MinimumSalary],
			i.[MaximumSalary],
			d.[Record_Id] as [old_Record_Id],
			i.[Record_Id],
			d.[EmployerShare] as [old_EmployerShare],
			i.[EmployerShare],
			d.[EmployeeShare] as [old_EmployeeShare],
			i.[EmployeeShare],
			d.[EmployeesCompensationShare] as [old_EmployeesCompensationShare],
			i.[EmployeesCompensationShare],
			d.[ProvidentFund] as [old_ProvidentFund],
			i.[ProvidentFund],
			d.[ProvidentEmployerShare] as [old_ProvidentEmployerShare],
			i.[ProvidentEmployerShare],
			d.[ProvidentEmployeeShare] as [old_ProvidentEmployeeShare],
			i.[ProvidentEmployeeShare],
			d.[RecordId] as [old_RecordId],
			i.[RecordId],
			d.[SalaryCredit] as [old_SalaryCredit],
			i.[SalaryCredit],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[MinimumSalary] = d.[MinimumSalary] AND
				i.[MaximumSalary] = d.[MaximumSalary]
	OPEN @cur
	DECLARE @MinimumSalary money
	DECLARE @MaximumSalary money
	DECLARE @old_Record_Id int
	DECLARE @Record_Id int
	DECLARE @old_EmployerShare money
	DECLARE @EmployerShare money
	DECLARE @old_EmployeeShare money
	DECLARE @EmployeeShare money
	DECLARE @old_EmployeesCompensationShare money
	DECLARE @EmployeesCompensationShare money
	DECLARE @old_ProvidentFund money
	DECLARE @ProvidentFund money
	DECLARE @old_ProvidentEmployerShare money
	DECLARE @ProvidentEmployerShare money
	DECLARE @old_ProvidentEmployeeShare money
	DECLARE @ProvidentEmployeeShare money
	DECLARE @old_RecordId int
	DECLARE @RecordId int
	DECLARE @old_SalaryCredit money
	DECLARE @SalaryCredit money
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@MinimumSalary,
		@MaximumSalary,
		@old_Record_Id,
		@Record_Id,
		@old_EmployerShare,
		@EmployerShare,
		@old_EmployeeShare,
		@EmployeeShare,
		@old_EmployeesCompensationShare,
		@EmployeesCompensationShare,
		@old_ProvidentFund,
		@ProvidentFund,
		@old_ProvidentEmployerShare,
		@ProvidentEmployerShare,
		@old_ProvidentEmployeeShare,
		@ProvidentEmployeeShare,
		@old_RecordId,
		@RecordId,
		@old_SalaryCredit,
		@SalaryCredit,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_SSS_xpoView_update]
			@MinimumSalary,
			@MaximumSalary,
			@old_Record_Id,
			@Record_Id,
			@old_EmployerShare,
			@EmployerShare,
			@old_EmployeeShare,
			@EmployeeShare,
			@old_EmployeesCompensationShare,
			@EmployeesCompensationShare,
			@old_ProvidentFund,
			@ProvidentFund,
			@old_ProvidentEmployerShare,
			@ProvidentEmployerShare,
			@old_ProvidentEmployeeShare,
			@ProvidentEmployeeShare,
			@old_RecordId,
			@RecordId,
			@old_SalaryCredit,
			@SalaryCredit,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@MinimumSalary,
			@MaximumSalary,
			@old_Record_Id,
			@Record_Id,
			@old_EmployerShare,
			@EmployerShare,
			@old_EmployeeShare,
			@EmployeeShare,
			@old_EmployeesCompensationShare,
			@EmployeesCompensationShare,
			@old_ProvidentFund,
			@ProvidentFund,
			@old_ProvidentEmployerShare,
			@ProvidentEmployerShare,
			@old_ProvidentEmployeeShare,
			@ProvidentEmployeeShare,
			@old_RecordId,
			@RecordId,
			@old_SalaryCredit,
			@SalaryCredit,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_SSS_xpoView_delete]
ON [SSS_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[MinimumSalary],
			[MaximumSalary],
			[Record_Id],
			[EmployerShare],
			[EmployeeShare],
			[EmployeesCompensationShare],
			[ProvidentFund],
			[ProvidentEmployerShare],
			[ProvidentEmployeeShare],
			[RecordId],
			[SalaryCredit],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @MinimumSalary money
	DECLARE @MaximumSalary money
	DECLARE @Record_Id int
	DECLARE @EmployerShare money
	DECLARE @EmployeeShare money
	DECLARE @EmployeesCompensationShare money
	DECLARE @ProvidentFund money
	DECLARE @ProvidentEmployerShare money
	DECLARE @ProvidentEmployeeShare money
	DECLARE @RecordId int
	DECLARE @SalaryCredit money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@MinimumSalary,
		@MaximumSalary,
		@Record_Id,
		@EmployerShare,
		@EmployeeShare,
		@EmployeesCompensationShare,
		@ProvidentFund,
		@ProvidentEmployerShare,
		@ProvidentEmployeeShare,
		@RecordId,
		@SalaryCredit,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_SSS_xpoView_delete]
			@MinimumSalary,
			@MaximumSalary,
			@Record_Id,
			@EmployerShare,
			@EmployeeShare,
			@EmployeesCompensationShare,
			@ProvidentFund,
			@ProvidentEmployerShare,
			@ProvidentEmployeeShare,
			@RecordId,
			@SalaryCredit,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@MinimumSalary,
			@MaximumSalary,
			@Record_Id,
			@EmployerShare,
			@EmployeeShare,
			@EmployeesCompensationShare,
			@ProvidentFund,
			@ProvidentEmployerShare,
			@ProvidentEmployeeShare,
			@RecordId,
			@SalaryCredit,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [WageType_xpoView] AS
	SELECT
		[PayType],
		[Description],
		[OptimisticLockField],
		[GCRecord]
	FROM [WageType]
GO
CREATE PROCEDURE [sp_WageType_xpoView_insert]
	@PayType nvarchar(15),
	@Description nvarchar(50),
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [WageType](
			[PayType],
			[Description],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@PayType,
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
CREATE PROCEDURE [sp_WageType_xpoView_update]
	@PayType nvarchar(15),
	@old_Description nvarchar(50),
	@Description nvarchar(50),
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [WageType] SET
		[Description]=@Description,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[PayType] = @PayType
GO
CREATE PROCEDURE [sp_WageType_xpoView_delete]
	@PayType nvarchar(15),
	@old_Description nvarchar(50),
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [WageType] WHERE
		[PayType] = @PayType
GO
CREATE TRIGGER [t_WageType_xpoView_insert]
ON [WageType_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[PayType],
			[Description],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @PayType nvarchar(15)
	DECLARE @Description nvarchar(50)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@PayType,
		@Description,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_WageType_xpoView_insert]
			@PayType,
			@Description,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@PayType,
			@Description,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_WageType_xpoView_update]
ON [WageType_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[PayType],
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
				i.[PayType] = d.[PayType]
	OPEN @cur
	DECLARE @PayType nvarchar(15)
	DECLARE @old_Description nvarchar(50)
	DECLARE @Description nvarchar(50)
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@PayType,
		@old_Description,
		@Description,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_WageType_xpoView_update]
			@PayType,
			@old_Description,
			@Description,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@PayType,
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
CREATE TRIGGER [t_WageType_xpoView_delete]
ON [WageType_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[PayType],
			[Description],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @PayType nvarchar(15)
	DECLARE @Description nvarchar(50)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@PayType,
		@Description,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_WageType_xpoView_delete]
			@PayType,
			@Description,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@PayType,
			@Description,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [LGUConfig_xpoView] AS
	SELECT
		[LGUCode],
		[LGUName],
		[LGUAddress],
		[LGULogo],
		[HostOfficeName],
		[MayorName],
		[MayorDesignation],
		[TreasurerName],
		[TreasurerDesignation],
		[OptimisticLockField],
		[GCRecord]
	FROM [LGUConfig]
GO
CREATE PROCEDURE [sp_LGUConfig_xpoView_insert]
	@LGUCode nvarchar(10),
	@LGUName nvarchar(50),
	@LGUAddress nvarchar(50),
	@LGULogo varbinary(max),
	@HostOfficeName nvarchar(50),
	@MayorName nvarchar(50),
	@MayorDesignation nvarchar(50),
	@TreasurerName nvarchar(50),
	@TreasurerDesignation nvarchar(50),
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [LGUConfig](
			[LGUCode],
			[LGUName],
			[LGUAddress],
			[LGULogo],
			[HostOfficeName],
			[MayorName],
			[MayorDesignation],
			[TreasurerName],
			[TreasurerDesignation],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@LGUCode,
			@LGUName,
			@LGUAddress,
			@LGULogo,
			@HostOfficeName,
			@MayorName,
			@MayorDesignation,
			@TreasurerName,
			@TreasurerDesignation,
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
CREATE PROCEDURE [sp_LGUConfig_xpoView_update]
	@LGUCode nvarchar(10),
	@old_LGUName nvarchar(50),
	@LGUName nvarchar(50),
	@old_LGUAddress nvarchar(50),
	@LGUAddress nvarchar(50),
	@old_LGULogo varbinary(max),
	@LGULogo varbinary(max),
	@old_HostOfficeName nvarchar(50),
	@HostOfficeName nvarchar(50),
	@old_MayorName nvarchar(50),
	@MayorName nvarchar(50),
	@old_MayorDesignation nvarchar(50),
	@MayorDesignation nvarchar(50),
	@old_TreasurerName nvarchar(50),
	@TreasurerName nvarchar(50),
	@old_TreasurerDesignation nvarchar(50),
	@TreasurerDesignation nvarchar(50),
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [LGUConfig] SET
		[LGUName]=@LGUName,
		[LGUAddress]=@LGUAddress,
		[LGULogo]=@LGULogo,
		[HostOfficeName]=@HostOfficeName,
		[MayorName]=@MayorName,
		[MayorDesignation]=@MayorDesignation,
		[TreasurerName]=@TreasurerName,
		[TreasurerDesignation]=@TreasurerDesignation,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[LGUCode] = @LGUCode
GO
CREATE PROCEDURE [sp_LGUConfig_xpoView_delete]
	@LGUCode nvarchar(10),
	@old_LGUName nvarchar(50),
	@old_LGUAddress nvarchar(50),
	@old_LGULogo varbinary(max),
	@old_HostOfficeName nvarchar(50),
	@old_MayorName nvarchar(50),
	@old_MayorDesignation nvarchar(50),
	@old_TreasurerName nvarchar(50),
	@old_TreasurerDesignation nvarchar(50),
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [LGUConfig] WHERE
		[LGUCode] = @LGUCode
GO
CREATE TRIGGER [t_LGUConfig_xpoView_insert]
ON [LGUConfig_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[LGUCode],
			[LGUName],
			[LGUAddress],
			[LGULogo],
			[HostOfficeName],
			[MayorName],
			[MayorDesignation],
			[TreasurerName],
			[TreasurerDesignation],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @LGUCode nvarchar(10)
	DECLARE @LGUName nvarchar(50)
	DECLARE @LGUAddress nvarchar(50)
	DECLARE @LGULogo varbinary(max)
	DECLARE @HostOfficeName nvarchar(50)
	DECLARE @MayorName nvarchar(50)
	DECLARE @MayorDesignation nvarchar(50)
	DECLARE @TreasurerName nvarchar(50)
	DECLARE @TreasurerDesignation nvarchar(50)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@LGUCode,
		@LGUName,
		@LGUAddress,
		@LGULogo,
		@HostOfficeName,
		@MayorName,
		@MayorDesignation,
		@TreasurerName,
		@TreasurerDesignation,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_LGUConfig_xpoView_insert]
			@LGUCode,
			@LGUName,
			@LGUAddress,
			@LGULogo,
			@HostOfficeName,
			@MayorName,
			@MayorDesignation,
			@TreasurerName,
			@TreasurerDesignation,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@LGUCode,
			@LGUName,
			@LGUAddress,
			@LGULogo,
			@HostOfficeName,
			@MayorName,
			@MayorDesignation,
			@TreasurerName,
			@TreasurerDesignation,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_LGUConfig_xpoView_update]
ON [LGUConfig_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[LGUCode],
			d.[LGUName] as [old_LGUName],
			i.[LGUName],
			d.[LGUAddress] as [old_LGUAddress],
			i.[LGUAddress],
			d.[LGULogo] as [old_LGULogo],
			i.[LGULogo],
			d.[HostOfficeName] as [old_HostOfficeName],
			i.[HostOfficeName],
			d.[MayorName] as [old_MayorName],
			i.[MayorName],
			d.[MayorDesignation] as [old_MayorDesignation],
			i.[MayorDesignation],
			d.[TreasurerName] as [old_TreasurerName],
			i.[TreasurerName],
			d.[TreasurerDesignation] as [old_TreasurerDesignation],
			i.[TreasurerDesignation],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[LGUCode] = d.[LGUCode]
	OPEN @cur
	DECLARE @LGUCode nvarchar(10)
	DECLARE @old_LGUName nvarchar(50)
	DECLARE @LGUName nvarchar(50)
	DECLARE @old_LGUAddress nvarchar(50)
	DECLARE @LGUAddress nvarchar(50)
	DECLARE @old_LGULogo varbinary(max)
	DECLARE @LGULogo varbinary(max)
	DECLARE @old_HostOfficeName nvarchar(50)
	DECLARE @HostOfficeName nvarchar(50)
	DECLARE @old_MayorName nvarchar(50)
	DECLARE @MayorName nvarchar(50)
	DECLARE @old_MayorDesignation nvarchar(50)
	DECLARE @MayorDesignation nvarchar(50)
	DECLARE @old_TreasurerName nvarchar(50)
	DECLARE @TreasurerName nvarchar(50)
	DECLARE @old_TreasurerDesignation nvarchar(50)
	DECLARE @TreasurerDesignation nvarchar(50)
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@LGUCode,
		@old_LGUName,
		@LGUName,
		@old_LGUAddress,
		@LGUAddress,
		@old_LGULogo,
		@LGULogo,
		@old_HostOfficeName,
		@HostOfficeName,
		@old_MayorName,
		@MayorName,
		@old_MayorDesignation,
		@MayorDesignation,
		@old_TreasurerName,
		@TreasurerName,
		@old_TreasurerDesignation,
		@TreasurerDesignation,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_LGUConfig_xpoView_update]
			@LGUCode,
			@old_LGUName,
			@LGUName,
			@old_LGUAddress,
			@LGUAddress,
			@old_LGULogo,
			@LGULogo,
			@old_HostOfficeName,
			@HostOfficeName,
			@old_MayorName,
			@MayorName,
			@old_MayorDesignation,
			@MayorDesignation,
			@old_TreasurerName,
			@TreasurerName,
			@old_TreasurerDesignation,
			@TreasurerDesignation,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@LGUCode,
			@old_LGUName,
			@LGUName,
			@old_LGUAddress,
			@LGUAddress,
			@old_LGULogo,
			@LGULogo,
			@old_HostOfficeName,
			@HostOfficeName,
			@old_MayorName,
			@MayorName,
			@old_MayorDesignation,
			@MayorDesignation,
			@old_TreasurerName,
			@TreasurerName,
			@old_TreasurerDesignation,
			@TreasurerDesignation,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_LGUConfig_xpoView_delete]
ON [LGUConfig_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[LGUCode],
			[LGUName],
			[LGUAddress],
			[LGULogo],
			[HostOfficeName],
			[MayorName],
			[MayorDesignation],
			[TreasurerName],
			[TreasurerDesignation],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @LGUCode nvarchar(10)
	DECLARE @LGUName nvarchar(50)
	DECLARE @LGUAddress nvarchar(50)
	DECLARE @LGULogo varbinary(max)
	DECLARE @HostOfficeName nvarchar(50)
	DECLARE @MayorName nvarchar(50)
	DECLARE @MayorDesignation nvarchar(50)
	DECLARE @TreasurerName nvarchar(50)
	DECLARE @TreasurerDesignation nvarchar(50)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@LGUCode,
		@LGUName,
		@LGUAddress,
		@LGULogo,
		@HostOfficeName,
		@MayorName,
		@MayorDesignation,
		@TreasurerName,
		@TreasurerDesignation,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_LGUConfig_xpoView_delete]
			@LGUCode,
			@LGUName,
			@LGUAddress,
			@LGULogo,
			@HostOfficeName,
			@MayorName,
			@MayorDesignation,
			@TreasurerName,
			@TreasurerDesignation,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@LGUCode,
			@LGUName,
			@LGUAddress,
			@LGULogo,
			@HostOfficeName,
			@MayorName,
			@MayorDesignation,
			@TreasurerName,
			@TreasurerDesignation,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [Batch_xpoView] AS
	SELECT
		[BatchCode],
		[BatchName],
		[OptimisticLockField],
		[GCRecord]
	FROM [Batch]
GO
CREATE PROCEDURE [sp_Batch_xpoView_insert]
	@BatchCode nvarchar(25),
	@BatchName nvarchar(50),
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [Batch](
			[BatchCode],
			[BatchName],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@BatchCode,
			@BatchName,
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
CREATE PROCEDURE [sp_Batch_xpoView_update]
	@BatchCode nvarchar(25),
	@old_BatchName nvarchar(50),
	@BatchName nvarchar(50),
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [Batch] SET
		[BatchName]=@BatchName,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[BatchCode] = @BatchCode
GO
CREATE PROCEDURE [sp_Batch_xpoView_delete]
	@BatchCode nvarchar(25),
	@old_BatchName nvarchar(50),
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [Batch] WHERE
		[BatchCode] = @BatchCode
GO
CREATE TRIGGER [t_Batch_xpoView_insert]
ON [Batch_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[BatchCode],
			[BatchName],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @BatchCode nvarchar(25)
	DECLARE @BatchName nvarchar(50)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@BatchCode,
		@BatchName,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Batch_xpoView_insert]
			@BatchCode,
			@BatchName,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@BatchCode,
			@BatchName,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_Batch_xpoView_update]
ON [Batch_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[BatchCode],
			d.[BatchName] as [old_BatchName],
			i.[BatchName],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[BatchCode] = d.[BatchCode]
	OPEN @cur
	DECLARE @BatchCode nvarchar(25)
	DECLARE @old_BatchName nvarchar(50)
	DECLARE @BatchName nvarchar(50)
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@BatchCode,
		@old_BatchName,
		@BatchName,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Batch_xpoView_update]
			@BatchCode,
			@old_BatchName,
			@BatchName,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@BatchCode,
			@old_BatchName,
			@BatchName,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_Batch_xpoView_delete]
ON [Batch_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[BatchCode],
			[BatchName],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @BatchCode nvarchar(25)
	DECLARE @BatchName nvarchar(50)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@BatchCode,
		@BatchName,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Batch_xpoView_delete]
			@BatchCode,
			@BatchName,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@BatchCode,
			@BatchName,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [TaxCode_xpoView] AS
	SELECT
		[TaxExemptionCode],
		[AmountOfExemption],
		[Description],
		[OptimisticLockField],
		[GCRecord]
	FROM [TaxCode]
GO
CREATE PROCEDURE [sp_TaxCode_xpoView_insert]
	@TaxExemptionCode nvarchar(15),
	@AmountOfExemption money,
	@Description nvarchar(50),
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [TaxCode](
			[TaxExemptionCode],
			[AmountOfExemption],
			[Description],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@TaxExemptionCode,
			@AmountOfExemption,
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
CREATE PROCEDURE [sp_TaxCode_xpoView_update]
	@TaxExemptionCode nvarchar(15),
	@old_AmountOfExemption money,
	@AmountOfExemption money,
	@old_Description nvarchar(50),
	@Description nvarchar(50),
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [TaxCode] SET
		[AmountOfExemption]=@AmountOfExemption,
		[Description]=@Description,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[TaxExemptionCode] = @TaxExemptionCode
GO
CREATE PROCEDURE [sp_TaxCode_xpoView_delete]
	@TaxExemptionCode nvarchar(15),
	@old_AmountOfExemption money,
	@old_Description nvarchar(50),
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [TaxCode] WHERE
		[TaxExemptionCode] = @TaxExemptionCode
GO
CREATE TRIGGER [t_TaxCode_xpoView_insert]
ON [TaxCode_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[TaxExemptionCode],
			[AmountOfExemption],
			[Description],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @TaxExemptionCode nvarchar(15)
	DECLARE @AmountOfExemption money
	DECLARE @Description nvarchar(50)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@TaxExemptionCode,
		@AmountOfExemption,
		@Description,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_TaxCode_xpoView_insert]
			@TaxExemptionCode,
			@AmountOfExemption,
			@Description,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@TaxExemptionCode,
			@AmountOfExemption,
			@Description,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_TaxCode_xpoView_update]
ON [TaxCode_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[TaxExemptionCode],
			d.[AmountOfExemption] as [old_AmountOfExemption],
			i.[AmountOfExemption],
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
				i.[TaxExemptionCode] = d.[TaxExemptionCode]
	OPEN @cur
	DECLARE @TaxExemptionCode nvarchar(15)
	DECLARE @old_AmountOfExemption money
	DECLARE @AmountOfExemption money
	DECLARE @old_Description nvarchar(50)
	DECLARE @Description nvarchar(50)
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@TaxExemptionCode,
		@old_AmountOfExemption,
		@AmountOfExemption,
		@old_Description,
		@Description,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_TaxCode_xpoView_update]
			@TaxExemptionCode,
			@old_AmountOfExemption,
			@AmountOfExemption,
			@old_Description,
			@Description,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@TaxExemptionCode,
			@old_AmountOfExemption,
			@AmountOfExemption,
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
CREATE TRIGGER [t_TaxCode_xpoView_delete]
ON [TaxCode_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[TaxExemptionCode],
			[AmountOfExemption],
			[Description],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @TaxExemptionCode nvarchar(15)
	DECLARE @AmountOfExemption money
	DECLARE @Description nvarchar(50)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@TaxExemptionCode,
		@AmountOfExemption,
		@Description,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_TaxCode_xpoView_delete]
			@TaxExemptionCode,
			@AmountOfExemption,
			@Description,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@TaxExemptionCode,
			@AmountOfExemption,
			@Description,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [SalaryGrade_xpoView] AS
	SELECT
		[SalaryGrade_ID],
		[step1],
		[step2],
		[step3],
		[step4],
		[step5],
		[step6],
		[step7],
		[step8],
		[OptimisticLockField],
		[GCRecord]
	FROM [SalaryGrade]
GO
CREATE PROCEDURE [sp_SalaryGrade_xpoView_insert]
	@SalaryGrade_ID int,
	@step1 money,
	@step2 money,
	@step3 money,
	@step4 money,
	@step5 money,
	@step6 money,
	@step7 money,
	@step8 money,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [SalaryGrade](
			[SalaryGrade_ID],
			[step1],
			[step2],
			[step3],
			[step4],
			[step5],
			[step6],
			[step7],
			[step8],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@SalaryGrade_ID,
			@step1,
			@step2,
			@step3,
			@step4,
			@step5,
			@step6,
			@step7,
			@step8,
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
CREATE PROCEDURE [sp_SalaryGrade_xpoView_update]
	@SalaryGrade_ID int,
	@old_step1 money,
	@step1 money,
	@old_step2 money,
	@step2 money,
	@old_step3 money,
	@step3 money,
	@old_step4 money,
	@step4 money,
	@old_step5 money,
	@step5 money,
	@old_step6 money,
	@step6 money,
	@old_step7 money,
	@step7 money,
	@old_step8 money,
	@step8 money,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [SalaryGrade] SET
		[step1]=@step1,
		[step2]=@step2,
		[step3]=@step3,
		[step4]=@step4,
		[step5]=@step5,
		[step6]=@step6,
		[step7]=@step7,
		[step8]=@step8,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[SalaryGrade_ID] = @SalaryGrade_ID
GO
CREATE PROCEDURE [sp_SalaryGrade_xpoView_delete]
	@SalaryGrade_ID int,
	@old_step1 money,
	@old_step2 money,
	@old_step3 money,
	@old_step4 money,
	@old_step5 money,
	@old_step6 money,
	@old_step7 money,
	@old_step8 money,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [SalaryGrade] WHERE
		[SalaryGrade_ID] = @SalaryGrade_ID
GO
CREATE TRIGGER [t_SalaryGrade_xpoView_insert]
ON [SalaryGrade_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[SalaryGrade_ID],
			[step1],
			[step2],
			[step3],
			[step4],
			[step5],
			[step6],
			[step7],
			[step8],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @SalaryGrade_ID int
	DECLARE @step1 money
	DECLARE @step2 money
	DECLARE @step3 money
	DECLARE @step4 money
	DECLARE @step5 money
	DECLARE @step6 money
	DECLARE @step7 money
	DECLARE @step8 money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@SalaryGrade_ID,
		@step1,
		@step2,
		@step3,
		@step4,
		@step5,
		@step6,
		@step7,
		@step8,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_SalaryGrade_xpoView_insert]
			@SalaryGrade_ID,
			@step1,
			@step2,
			@step3,
			@step4,
			@step5,
			@step6,
			@step7,
			@step8,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@SalaryGrade_ID,
			@step1,
			@step2,
			@step3,
			@step4,
			@step5,
			@step6,
			@step7,
			@step8,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_SalaryGrade_xpoView_update]
ON [SalaryGrade_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[SalaryGrade_ID],
			d.[step1] as [old_step1],
			i.[step1],
			d.[step2] as [old_step2],
			i.[step2],
			d.[step3] as [old_step3],
			i.[step3],
			d.[step4] as [old_step4],
			i.[step4],
			d.[step5] as [old_step5],
			i.[step5],
			d.[step6] as [old_step6],
			i.[step6],
			d.[step7] as [old_step7],
			i.[step7],
			d.[step8] as [old_step8],
			i.[step8],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[SalaryGrade_ID] = d.[SalaryGrade_ID]
	OPEN @cur
	DECLARE @SalaryGrade_ID int
	DECLARE @old_step1 money
	DECLARE @step1 money
	DECLARE @old_step2 money
	DECLARE @step2 money
	DECLARE @old_step3 money
	DECLARE @step3 money
	DECLARE @old_step4 money
	DECLARE @step4 money
	DECLARE @old_step5 money
	DECLARE @step5 money
	DECLARE @old_step6 money
	DECLARE @step6 money
	DECLARE @old_step7 money
	DECLARE @step7 money
	DECLARE @old_step8 money
	DECLARE @step8 money
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@SalaryGrade_ID,
		@old_step1,
		@step1,
		@old_step2,
		@step2,
		@old_step3,
		@step3,
		@old_step4,
		@step4,
		@old_step5,
		@step5,
		@old_step6,
		@step6,
		@old_step7,
		@step7,
		@old_step8,
		@step8,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_SalaryGrade_xpoView_update]
			@SalaryGrade_ID,
			@old_step1,
			@step1,
			@old_step2,
			@step2,
			@old_step3,
			@step3,
			@old_step4,
			@step4,
			@old_step5,
			@step5,
			@old_step6,
			@step6,
			@old_step7,
			@step7,
			@old_step8,
			@step8,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@SalaryGrade_ID,
			@old_step1,
			@step1,
			@old_step2,
			@step2,
			@old_step3,
			@step3,
			@old_step4,
			@step4,
			@old_step5,
			@step5,
			@old_step6,
			@step6,
			@old_step7,
			@step7,
			@old_step8,
			@step8,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_SalaryGrade_xpoView_delete]
ON [SalaryGrade_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[SalaryGrade_ID],
			[step1],
			[step2],
			[step3],
			[step4],
			[step5],
			[step6],
			[step7],
			[step8],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @SalaryGrade_ID int
	DECLARE @step1 money
	DECLARE @step2 money
	DECLARE @step3 money
	DECLARE @step4 money
	DECLARE @step5 money
	DECLARE @step6 money
	DECLARE @step7 money
	DECLARE @step8 money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@SalaryGrade_ID,
		@step1,
		@step2,
		@step3,
		@step4,
		@step5,
		@step6,
		@step7,
		@step8,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_SalaryGrade_xpoView_delete]
			@SalaryGrade_ID,
			@step1,
			@step2,
			@step3,
			@step4,
			@step5,
			@step6,
			@step7,
			@step8,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@SalaryGrade_ID,
			@step1,
			@step2,
			@step3,
			@step4,
			@step5,
			@step6,
			@step7,
			@step8,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [PHIC_xpoView] AS
	SELECT
		[MinimumSalary],
		[MaximumSalary],
		[Salary],
		[EmployerShare],
		[EmployeeShare],
		[OptimisticLockField],
		[GCRecord]
	FROM [PHIC]
GO
CREATE PROCEDURE [sp_PHIC_xpoView_insert]
	@MinimumSalary money,
	@MaximumSalary money,
	@Salary money,
	@EmployerShare money,
	@EmployeeShare money,
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [PHIC](
			[MinimumSalary],
			[MaximumSalary],
			[Salary],
			[EmployerShare],
			[EmployeeShare],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@MinimumSalary,
			@MaximumSalary,
			@Salary,
			@EmployerShare,
			@EmployeeShare,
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
CREATE PROCEDURE [sp_PHIC_xpoView_update]
	@MinimumSalary money,
	@old_MaximumSalary money,
	@MaximumSalary money,
	@old_Salary money,
	@Salary money,
	@old_EmployerShare money,
	@EmployerShare money,
	@old_EmployeeShare money,
	@EmployeeShare money,
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [PHIC] SET
		[MaximumSalary]=@MaximumSalary,
		[Salary]=@Salary,
		[EmployerShare]=@EmployerShare,
		[EmployeeShare]=@EmployeeShare,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[MinimumSalary] = @MinimumSalary
GO
CREATE PROCEDURE [sp_PHIC_xpoView_delete]
	@MinimumSalary money,
	@old_MaximumSalary money,
	@old_Salary money,
	@old_EmployerShare money,
	@old_EmployeeShare money,
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [PHIC] WHERE
		[MinimumSalary] = @MinimumSalary
GO
CREATE TRIGGER [t_PHIC_xpoView_insert]
ON [PHIC_xpoView]
INSTEAD OF INSERT AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[MinimumSalary],
			[MaximumSalary],
			[Salary],
			[EmployerShare],
			[EmployeeShare],
			[OptimisticLockField],
			[GCRecord]
		FROM inserted
	OPEN @cur
	DECLARE @MinimumSalary money
	DECLARE @MaximumSalary money
	DECLARE @Salary money
	DECLARE @EmployerShare money
	DECLARE @EmployeeShare money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@MinimumSalary,
		@MaximumSalary,
		@Salary,
		@EmployerShare,
		@EmployeeShare,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PHIC_xpoView_insert]
			@MinimumSalary,
			@MaximumSalary,
			@Salary,
			@EmployerShare,
			@EmployeeShare,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@MinimumSalary,
			@MaximumSalary,
			@Salary,
			@EmployerShare,
			@EmployeeShare,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_PHIC_xpoView_update]
ON [PHIC_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[MinimumSalary],
			d.[MaximumSalary] as [old_MaximumSalary],
			i.[MaximumSalary],
			d.[Salary] as [old_Salary],
			i.[Salary],
			d.[EmployerShare] as [old_EmployerShare],
			i.[EmployerShare],
			d.[EmployeeShare] as [old_EmployeeShare],
			i.[EmployeeShare],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[MinimumSalary] = d.[MinimumSalary]
	OPEN @cur
	DECLARE @MinimumSalary money
	DECLARE @old_MaximumSalary money
	DECLARE @MaximumSalary money
	DECLARE @old_Salary money
	DECLARE @Salary money
	DECLARE @old_EmployerShare money
	DECLARE @EmployerShare money
	DECLARE @old_EmployeeShare money
	DECLARE @EmployeeShare money
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@MinimumSalary,
		@old_MaximumSalary,
		@MaximumSalary,
		@old_Salary,
		@Salary,
		@old_EmployerShare,
		@EmployerShare,
		@old_EmployeeShare,
		@EmployeeShare,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PHIC_xpoView_update]
			@MinimumSalary,
			@old_MaximumSalary,
			@MaximumSalary,
			@old_Salary,
			@Salary,
			@old_EmployerShare,
			@EmployerShare,
			@old_EmployeeShare,
			@EmployeeShare,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@MinimumSalary,
			@old_MaximumSalary,
			@MaximumSalary,
			@old_Salary,
			@Salary,
			@old_EmployerShare,
			@EmployerShare,
			@old_EmployeeShare,
			@EmployeeShare,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_PHIC_xpoView_delete]
ON [PHIC_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[MinimumSalary],
			[MaximumSalary],
			[Salary],
			[EmployerShare],
			[EmployeeShare],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @MinimumSalary money
	DECLARE @MaximumSalary money
	DECLARE @Salary money
	DECLARE @EmployerShare money
	DECLARE @EmployeeShare money
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@MinimumSalary,
		@MaximumSalary,
		@Salary,
		@EmployerShare,
		@EmployeeShare,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_PHIC_xpoView_delete]
			@MinimumSalary,
			@MaximumSalary,
			@Salary,
			@EmployerShare,
			@EmployeeShare,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@MinimumSalary,
			@MaximumSalary,
			@Salary,
			@EmployerShare,
			@EmployeeShare,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO

CREATE VIEW [Agencies_xpoView] AS
	SELECT
		[Address],
		[AgencyID] AS XpoIdentityColumn,
		[AgencyName],
		[AgencyType],
		[OptimisticLockField],
		[GCRecord]
	FROM [Agencies]
GO
CREATE PROCEDURE [sp_Agencies_xpoView_insert]
	@Address nvarchar(50),
	@XpoIdentityColumn int OUT,
	@AgencyName nvarchar(50),
	@AgencyType nvarchar(3),
	@OptimisticLockField int,
	@GCRecord int
AS
BEGIN
	BEGIN TRY
		INSERT INTO [Agencies](
			[Address],
			[AgencyName],
			[AgencyType],
			[OptimisticLockField],
			[GCRecord]
		)
		VALUES(
			@Address,
			@AgencyName,
			@AgencyType,
			@OptimisticLockField,
			@GCRecord
		);
		SET @XpoIdentityColumn = SCOPE_IDENTITY();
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
CREATE PROCEDURE [sp_Agencies_xpoView_update]
	@AgencyID int,
	@old_Address nvarchar(50),
	@Address nvarchar(50),
	@old_AgencyName nvarchar(50),
	@AgencyName nvarchar(50),
	@old_AgencyType nvarchar(3),
	@AgencyType nvarchar(3),
	@old_OptimisticLockField int,
	@OptimisticLockField int,
	@old_GCRecord int,
	@GCRecord int
AS
	UPDATE [Agencies] SET
		[Address]=@Address,
		[AgencyName]=@AgencyName,
		[AgencyType]=@AgencyType,
		[OptimisticLockField]=@OptimisticLockField,
		[GCRecord]=@GCRecord
	WHERE
		[AgencyID] = @AgencyID
GO
CREATE PROCEDURE [sp_Agencies_xpoView_delete]
	@AgencyID int,
	@old_Address nvarchar(50),
	@old_AgencyName nvarchar(50),
	@old_AgencyType nvarchar(3),
	@old_OptimisticLockField int,
	@old_GCRecord int
AS
	DELETE FROM [Agencies] WHERE
		[AgencyID] = @AgencyID
GO
CREATE TRIGGER [t_Agencies_xpoView_insert]
ON [Agencies_xpoView]
INSTEAD OF INSERT AS
BEGIN
	RAISERROR('Use sp_Agencies_xpoView_insert instead', 16, 1, null);
END
GO
CREATE TRIGGER [t_Agencies_xpoView_update]
ON [Agencies_xpoView]
INSTEAD OF UPDATE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			i.[XpoIdentityColumn],
			d.[Address] as [old_Address],
			i.[Address],
			d.[AgencyName] as [old_AgencyName],
			i.[AgencyName],
			d.[AgencyType] as [old_AgencyType],
			i.[AgencyType],
			d.[OptimisticLockField] as [old_OptimisticLockField],
			i.[OptimisticLockField],
			d.[GCRecord] as [old_GCRecord],
			i.[GCRecord]
		FROM
			inserted i
			INNER JOIN
			deleted d
			ON
				i.[XpoIdentityColumn] = d.[XpoIdentityColumn]
	OPEN @cur
	DECLARE @XpoIdentityColumn int
	DECLARE @old_Address nvarchar(50)
	DECLARE @Address nvarchar(50)
	DECLARE @old_AgencyName nvarchar(50)
	DECLARE @AgencyName nvarchar(50)
	DECLARE @old_AgencyType nvarchar(3)
	DECLARE @AgencyType nvarchar(3)
	DECLARE @old_OptimisticLockField int
	DECLARE @OptimisticLockField int
	DECLARE @old_GCRecord int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@XpoIdentityColumn,
		@old_Address,
		@Address,
		@old_AgencyName,
		@AgencyName,
		@old_AgencyType,
		@AgencyType,
		@old_OptimisticLockField,
		@OptimisticLockField,
		@old_GCRecord,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Agencies_xpoView_update]
			@XpoIdentityColumn,
			@old_Address,
			@Address,
			@old_AgencyName,
			@AgencyName,
			@old_AgencyType,
			@AgencyType,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@XpoIdentityColumn,
			@old_Address,
			@Address,
			@old_AgencyName,
			@AgencyName,
			@old_AgencyType,
			@AgencyType,
			@old_OptimisticLockField,
			@OptimisticLockField,
			@old_GCRecord,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO
CREATE TRIGGER [t_Agencies_xpoView_delete]
ON [Agencies_xpoView]
INSTEAD OF DELETE AS
BEGIN
	DECLARE @cur CURSOR
	SET @cur = CURSOR FOR
		SELECT
			[Address],
			[XpoIdentityColumn],
			[AgencyName],
			[AgencyType],
			[OptimisticLockField],
			[GCRecord]
		FROM deleted
	OPEN @cur
	DECLARE @Address nvarchar(50)
	DECLARE @XpoIdentityColumn int
	DECLARE @AgencyName nvarchar(50)
	DECLARE @AgencyType nvarchar(3)
	DECLARE @OptimisticLockField int
	DECLARE @GCRecord int
	FETCH NEXT FROM @cur INTO
		@Address,
		@XpoIdentityColumn,
		@AgencyName,
		@AgencyType,
		@OptimisticLockField,
		@GCRecord
	WHILE(@@fetch_status <> -1)
	BEGIN
		EXEC [sp_Agencies_xpoView_delete]
			@XpoIdentityColumn,
			@Address,
			@AgencyName,
			@AgencyType,
			@OptimisticLockField,
			@GCRecord
		FETCH NEXT FROM @cur INTO
			@Address,
			@XpoIdentityColumn,
			@AgencyName,
			@AgencyType,
			@OptimisticLockField,
			@GCRecord
	END
	CLOSE @cur
	DEALLOCATE @cur
END
GO


/*
DROP TRIGGER [t_ALOBS_xpoView_delete]
GO
DROP TRIGGER [t_ALOBS_xpoView_update]
GO
DROP TRIGGER [t_ALOBS_xpoView_insert]
GO
DROP PROCEDURE [sp_ALOBS_xpoView_delete]
GO
DROP PROCEDURE [sp_ALOBS_xpoView_update]
GO
DROP PROCEDURE [sp_ALOBS_xpoView_insert]
GO
DROP VIEW [ALOBS_xpoView]
GO

DROP TRIGGER [t_ALOBSDetail_xpoView_delete]
GO
DROP TRIGGER [t_ALOBSDetail_xpoView_update]
GO
DROP TRIGGER [t_ALOBSDetail_xpoView_insert]
GO
DROP PROCEDURE [sp_ALOBSDetail_xpoView_delete]
GO
DROP PROCEDURE [sp_ALOBSDetail_xpoView_update]
GO
DROP PROCEDURE [sp_ALOBSDetail_xpoView_insert]
GO
DROP VIEW [ALOBSDetail_xpoView]
GO

DROP TRIGGER [t_Deduction_xpoView_delete]
GO
DROP TRIGGER [t_Deduction_xpoView_update]
GO
DROP TRIGGER [t_Deduction_xpoView_insert]
GO
DROP PROCEDURE [sp_Deduction_xpoView_delete]
GO
DROP PROCEDURE [sp_Deduction_xpoView_update]
GO
DROP PROCEDURE [sp_Deduction_xpoView_insert]
GO
DROP VIEW [Deduction_xpoView]
GO

DROP TRIGGER [t_DeductionAdjustment_xpoView_delete]
GO
DROP TRIGGER [t_DeductionAdjustment_xpoView_update]
GO
DROP TRIGGER [t_DeductionAdjustment_xpoView_insert]
GO
DROP PROCEDURE [sp_DeductionAdjustment_xpoView_delete]
GO
DROP PROCEDURE [sp_DeductionAdjustment_xpoView_update]
GO
DROP PROCEDURE [sp_DeductionAdjustment_xpoView_insert]
GO
DROP VIEW [DeductionAdjustment_xpoView]
GO

DROP TRIGGER [t_DeductionAuthorization_xpoView_delete]
GO
DROP TRIGGER [t_DeductionAuthorization_xpoView_update]
GO
DROP TRIGGER [t_DeductionAuthorization_xpoView_insert]
GO
DROP PROCEDURE [sp_DeductionAuthorization_xpoView_delete]
GO
DROP PROCEDURE [sp_DeductionAuthorization_xpoView_update]
GO
DROP PROCEDURE [sp_DeductionAuthorization_xpoView_insert]
GO
DROP VIEW [DeductionAuthorization_xpoView]
GO

DROP TRIGGER [t_DeductionCategory_xpoView_delete]
GO
DROP TRIGGER [t_DeductionCategory_xpoView_update]
GO
DROP TRIGGER [t_DeductionCategory_xpoView_insert]
GO
DROP PROCEDURE [sp_DeductionCategory_xpoView_delete]
GO
DROP PROCEDURE [sp_DeductionCategory_xpoView_update]
GO
DROP PROCEDURE [sp_DeductionCategory_xpoView_insert]
GO
DROP VIEW [DeductionCategory_xpoView]
GO

DROP TRIGGER [t_DeductionJournal_xpoView_delete]
GO
DROP TRIGGER [t_DeductionJournal_xpoView_update]
GO
DROP TRIGGER [t_DeductionJournal_xpoView_insert]
GO
DROP PROCEDURE [sp_DeductionJournal_xpoView_delete]
GO
DROP PROCEDURE [sp_DeductionJournal_xpoView_update]
GO
DROP PROCEDURE [sp_DeductionJournal_xpoView_insert]
GO
DROP VIEW [DeductionJournal_xpoView]
GO

DROP TRIGGER [t_DeductionLedger_xpoView_delete]
GO
DROP TRIGGER [t_DeductionLedger_xpoView_update]
GO
DROP TRIGGER [t_DeductionLedger_xpoView_insert]
GO
DROP PROCEDURE [sp_DeductionLedger_xpoView_delete]
GO
DROP PROCEDURE [sp_DeductionLedger_xpoView_update]
GO
DROP PROCEDURE [sp_DeductionLedger_xpoView_insert]
GO
DROP VIEW [DeductionLedger_xpoView]
GO

DROP TRIGGER [t_DeductionLedgerHeader_xpoView_delete]
GO
DROP TRIGGER [t_DeductionLedgerHeader_xpoView_update]
GO
DROP TRIGGER [t_DeductionLedgerHeader_xpoView_insert]
GO
DROP PROCEDURE [sp_DeductionLedgerHeader_xpoView_delete]
GO
DROP PROCEDURE [sp_DeductionLedgerHeader_xpoView_update]
GO
DROP PROCEDURE [sp_DeductionLedgerHeader_xpoView_insert]
GO
DROP VIEW [DeductionLedgerHeader_xpoView]
GO

DROP TRIGGER [t_DeductionSetup_xpoView_delete]
GO
DROP TRIGGER [t_DeductionSetup_xpoView_update]
GO
DROP TRIGGER [t_DeductionSetup_xpoView_insert]
GO
DROP PROCEDURE [sp_DeductionSetup_xpoView_delete]
GO
DROP PROCEDURE [sp_DeductionSetup_xpoView_update]
GO
DROP PROCEDURE [sp_DeductionSetup_xpoView_insert]
GO
DROP VIEW [DeductionSetup_xpoView]
GO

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

DROP TRIGGER [t_EmployeeBenefit_xpoView_delete]
GO
DROP TRIGGER [t_EmployeeBenefit_xpoView_update]
GO
DROP TRIGGER [t_EmployeeBenefit_xpoView_insert]
GO
DROP PROCEDURE [sp_EmployeeBenefit_xpoView_delete]
GO
DROP PROCEDURE [sp_EmployeeBenefit_xpoView_update]
GO
DROP PROCEDURE [sp_EmployeeBenefit_xpoView_insert]
GO
DROP VIEW [EmployeeBenefit_xpoView]
GO

DROP TRIGGER [t_EmployeeBenefits_xpoView_delete]
GO
DROP TRIGGER [t_EmployeeBenefits_xpoView_update]
GO
DROP TRIGGER [t_EmployeeBenefits_xpoView_insert]
GO
DROP PROCEDURE [sp_EmployeeBenefits_xpoView_delete]
GO
DROP PROCEDURE [sp_EmployeeBenefits_xpoView_update]
GO
DROP PROCEDURE [sp_EmployeeBenefits_xpoView_insert]
GO
DROP VIEW [EmployeeBenefits_xpoView]
GO

DROP TRIGGER [t_EmployeePayrollSetup_xpoView_delete]
GO
DROP TRIGGER [t_EmployeePayrollSetup_xpoView_update]
GO
DROP TRIGGER [t_EmployeePayrollSetup_xpoView_insert]
GO
DROP PROCEDURE [sp_EmployeePayrollSetup_xpoView_delete]
GO
DROP PROCEDURE [sp_EmployeePayrollSetup_xpoView_update]
GO
DROP PROCEDURE [sp_EmployeePayrollSetup_xpoView_insert]
GO
DROP VIEW [EmployeePayrollSetup_xpoView]
GO

DROP TRIGGER [t_Employment_xpoView_delete]
GO
DROP TRIGGER [t_Employment_xpoView_update]
GO
DROP TRIGGER [t_Employment_xpoView_insert]
GO
DROP PROCEDURE [sp_Employment_xpoView_delete]
GO
DROP PROCEDURE [sp_Employment_xpoView_update]
GO
DROP PROCEDURE [sp_Employment_xpoView_insert]
GO
DROP VIEW [Employment_xpoView]
GO

DROP TRIGGER [t_EmploymentLog_xpoView_delete]
GO
DROP TRIGGER [t_EmploymentLog_xpoView_update]
GO
DROP TRIGGER [t_EmploymentLog_xpoView_insert]
GO
DROP PROCEDURE [sp_EmploymentLog_xpoView_delete]
GO
DROP PROCEDURE [sp_EmploymentLog_xpoView_update]
GO
DROP PROCEDURE [sp_EmploymentLog_xpoView_insert]
GO
DROP VIEW [EmploymentLog_xpoView]
GO

DROP TRIGGER [t_ExpenseAccount_xpoView_delete]
GO
DROP TRIGGER [t_ExpenseAccount_xpoView_update]
GO
DROP TRIGGER [t_ExpenseAccount_xpoView_insert]
GO
DROP PROCEDURE [sp_ExpenseAccount_xpoView_delete]
GO
DROP PROCEDURE [sp_ExpenseAccount_xpoView_update]
GO
DROP PROCEDURE [sp_ExpenseAccount_xpoView_insert]
GO
DROP VIEW [ExpenseAccount_xpoView]
GO

DROP TRIGGER [t_FinalTaxSetup_xpoView_delete]
GO
DROP TRIGGER [t_FinalTaxSetup_xpoView_update]
GO
DROP TRIGGER [t_FinalTaxSetup_xpoView_insert]
GO
DROP PROCEDURE [sp_FinalTaxSetup_xpoView_delete]
GO
DROP PROCEDURE [sp_FinalTaxSetup_xpoView_update]
GO
DROP PROCEDURE [sp_FinalTaxSetup_xpoView_insert]
GO
DROP VIEW [FinalTaxSetup_xpoView]
GO

DROP TRIGGER [t_GSIS_xpoView_delete]
GO
DROP TRIGGER [t_GSIS_xpoView_update]
GO
DROP TRIGGER [t_GSIS_xpoView_insert]
GO
DROP PROCEDURE [sp_GSIS_xpoView_delete]
GO
DROP PROCEDURE [sp_GSIS_xpoView_update]
GO
DROP PROCEDURE [sp_GSIS_xpoView_insert]
GO
DROP VIEW [GSIS_xpoView]
GO

DROP TRIGGER [t_HDMF_xpoView_delete]
GO
DROP TRIGGER [t_HDMF_xpoView_update]
GO
DROP TRIGGER [t_HDMF_xpoView_insert]
GO
DROP PROCEDURE [sp_HDMF_xpoView_delete]
GO
DROP PROCEDURE [sp_HDMF_xpoView_update]
GO
DROP PROCEDURE [sp_HDMF_xpoView_insert]
GO
DROP VIEW [HDMF_xpoView]
GO

DROP TRIGGER [t_HealthCareTaxExemption_xpoView_delete]
GO
DROP TRIGGER [t_HealthCareTaxExemption_xpoView_update]
GO
DROP TRIGGER [t_HealthCareTaxExemption_xpoView_insert]
GO
DROP PROCEDURE [sp_HealthCareTaxExemption_xpoView_delete]
GO
DROP PROCEDURE [sp_HealthCareTaxExemption_xpoView_update]
GO
DROP PROCEDURE [sp_HealthCareTaxExemption_xpoView_insert]
GO
DROP VIEW [HealthCareTaxExemption_xpoView]
GO

DROP TRIGGER [t_Income_xpoView_delete]
GO
DROP TRIGGER [t_Income_xpoView_update]
GO
DROP TRIGGER [t_Income_xpoView_insert]
GO
DROP PROCEDURE [sp_Income_xpoView_delete]
GO
DROP PROCEDURE [sp_Income_xpoView_update]
GO
DROP PROCEDURE [sp_Income_xpoView_insert]
GO
DROP VIEW [Income_xpoView]
GO

DROP TRIGGER [t_IncomeCategory_xpoView_delete]
GO
DROP TRIGGER [t_IncomeCategory_xpoView_update]
GO
DROP TRIGGER [t_IncomeCategory_xpoView_insert]
GO
DROP PROCEDURE [sp_IncomeCategory_xpoView_delete]
GO
DROP PROCEDURE [sp_IncomeCategory_xpoView_update]
GO
DROP PROCEDURE [sp_IncomeCategory_xpoView_insert]
GO
DROP VIEW [IncomeCategory_xpoView]
GO

DROP TRIGGER [t_IncomeJournal_xpoView_delete]
GO
DROP TRIGGER [t_IncomeJournal_xpoView_update]
GO
DROP TRIGGER [t_IncomeJournal_xpoView_insert]
GO
DROP PROCEDURE [sp_IncomeJournal_xpoView_delete]
GO
DROP PROCEDURE [sp_IncomeJournal_xpoView_update]
GO
DROP PROCEDURE [sp_IncomeJournal_xpoView_insert]
GO
DROP VIEW [IncomeJournal_xpoView]
GO

DROP TRIGGER [t_IncomeSetup_xpoView_delete]
GO
DROP TRIGGER [t_IncomeSetup_xpoView_update]
GO
DROP TRIGGER [t_IncomeSetup_xpoView_insert]
GO
DROP PROCEDURE [sp_IncomeSetup_xpoView_delete]
GO
DROP PROCEDURE [sp_IncomeSetup_xpoView_update]
GO
DROP PROCEDURE [sp_IncomeSetup_xpoView_insert]
GO
DROP VIEW [IncomeSetup_xpoView]
GO

DROP TRIGGER [t_ITWSetup_xpoView_delete]
GO
DROP TRIGGER [t_ITWSetup_xpoView_update]
GO
DROP TRIGGER [t_ITWSetup_xpoView_insert]
GO
DROP PROCEDURE [sp_ITWSetup_xpoView_delete]
GO
DROP PROCEDURE [sp_ITWSetup_xpoView_update]
GO
DROP PROCEDURE [sp_ITWSetup_xpoView_insert]
GO
DROP VIEW [ITWSetup_xpoView]
GO

DROP TRIGGER [t_ManhourInput_xpoView_delete]
GO
DROP TRIGGER [t_ManhourInput_xpoView_update]
GO
DROP TRIGGER [t_ManhourInput_xpoView_insert]
GO
DROP PROCEDURE [sp_ManhourInput_xpoView_delete]
GO
DROP PROCEDURE [sp_ManhourInput_xpoView_update]
GO
DROP PROCEDURE [sp_ManhourInput_xpoView_insert]
GO
DROP VIEW [ManhourInput_xpoView]
GO

DROP TRIGGER [t_ManhourDeduction_xpoView_delete]
GO
DROP TRIGGER [t_ManhourDeduction_xpoView_update]
GO
DROP TRIGGER [t_ManhourDeduction_xpoView_insert]
GO
DROP PROCEDURE [sp_ManhourDeduction_xpoView_delete]
GO
DROP PROCEDURE [sp_ManhourDeduction_xpoView_update]
GO
DROP PROCEDURE [sp_ManhourDeduction_xpoView_insert]
GO
DROP VIEW [ManhourDeduction_xpoView]
GO

DROP TRIGGER [t_ManhourJournal_xpoView_delete]
GO
DROP TRIGGER [t_ManhourJournal_xpoView_update]
GO
DROP TRIGGER [t_ManhourJournal_xpoView_insert]
GO
DROP PROCEDURE [sp_ManhourJournal_xpoView_delete]
GO
DROP PROCEDURE [sp_ManhourJournal_xpoView_update]
GO
DROP PROCEDURE [sp_ManhourJournal_xpoView_insert]
GO
DROP VIEW [ManhourJournal_xpoView]
GO

DROP TRIGGER [t_PagIBIG_xpoView_delete]
GO
DROP TRIGGER [t_PagIBIG_xpoView_update]
GO
DROP TRIGGER [t_PagIBIG_xpoView_insert]
GO
DROP PROCEDURE [sp_PagIBIG_xpoView_delete]
GO
DROP PROCEDURE [sp_PagIBIG_xpoView_update]
GO
DROP PROCEDURE [sp_PagIBIG_xpoView_insert]
GO
DROP VIEW [PagIBIG_xpoView]
GO

DROP TRIGGER [t_PayrollGroup_xpoView_delete]
GO
DROP TRIGGER [t_PayrollGroup_xpoView_update]
GO
DROP TRIGGER [t_PayrollGroup_xpoView_insert]
GO
DROP PROCEDURE [sp_PayrollGroup_xpoView_delete]
GO
DROP PROCEDURE [sp_PayrollGroup_xpoView_update]
GO
DROP PROCEDURE [sp_PayrollGroup_xpoView_insert]
GO
DROP VIEW [PayrollGroup_xpoView]
GO

DROP TRIGGER [t_PayrollJournal_xpoView_delete]
GO
DROP TRIGGER [t_PayrollJournal_xpoView_update]
GO
DROP TRIGGER [t_PayrollJournal_xpoView_insert]
GO
DROP PROCEDURE [sp_PayrollJournal_xpoView_delete]
GO
DROP PROCEDURE [sp_PayrollJournal_xpoView_update]
GO
DROP PROCEDURE [sp_PayrollJournal_xpoView_insert]
GO
DROP VIEW [PayrollJournal_xpoView]
GO

DROP TRIGGER [t_PayrollPeriod_xpoView_delete]
GO
DROP TRIGGER [t_PayrollPeriod_xpoView_update]
GO
DROP TRIGGER [t_PayrollPeriod_xpoView_insert]
GO
DROP PROCEDURE [sp_PayrollPeriod_xpoView_delete]
GO
DROP PROCEDURE [sp_PayrollPeriod_xpoView_update]
GO
DROP PROCEDURE [sp_PayrollPeriod_xpoView_insert]
GO
DROP VIEW [PayrollPeriod_xpoView]
GO

DROP TRIGGER [t_PayrollRegister_xpoView_delete]
GO
DROP TRIGGER [t_PayrollRegister_xpoView_update]
GO
DROP TRIGGER [t_PayrollRegister_xpoView_insert]
GO
DROP PROCEDURE [sp_PayrollRegister_xpoView_delete]
GO
DROP PROCEDURE [sp_PayrollRegister_xpoView_update]
GO
DROP PROCEDURE [sp_PayrollRegister_xpoView_insert]
GO
DROP VIEW [PayrollRegister_xpoView]
GO

DROP TRIGGER [t_PayrollReport_xpoView_delete]
GO
DROP TRIGGER [t_PayrollReport_xpoView_update]
GO
DROP TRIGGER [t_PayrollReport_xpoView_insert]
GO
DROP PROCEDURE [sp_PayrollReport_xpoView_delete]
GO
DROP PROCEDURE [sp_PayrollReport_xpoView_update]
GO
DROP PROCEDURE [sp_PayrollReport_xpoView_insert]
GO
DROP VIEW [PayrollReport_xpoView]
GO

DROP TRIGGER [t_PayrollSession_xpoView_delete]
GO
DROP TRIGGER [t_PayrollSession_xpoView_update]
GO
DROP TRIGGER [t_PayrollSession_xpoView_insert]
GO
DROP PROCEDURE [sp_PayrollSession_xpoView_delete]
GO
DROP PROCEDURE [sp_PayrollSession_xpoView_update]
GO
DROP PROCEDURE [sp_PayrollSession_xpoView_insert]
GO
DROP VIEW [PayrollSession_xpoView]
GO

DROP TRIGGER [t_PayrollTransaction_xpoView_delete]
GO
DROP TRIGGER [t_PayrollTransaction_xpoView_update]
GO
DROP TRIGGER [t_PayrollTransaction_xpoView_insert]
GO
DROP PROCEDURE [sp_PayrollTransaction_xpoView_delete]
GO
DROP PROCEDURE [sp_PayrollTransaction_xpoView_update]
GO
DROP PROCEDURE [sp_PayrollTransaction_xpoView_insert]
GO
DROP VIEW [PayrollTransaction_xpoView]
GO

DROP TRIGGER [t_PayType_xpoView_delete]
GO
DROP TRIGGER [t_PayType_xpoView_update]
GO
DROP TRIGGER [t_PayType_xpoView_insert]
GO
DROP PROCEDURE [sp_PayType_xpoView_delete]
GO
DROP PROCEDURE [sp_PayType_xpoView_update]
GO
DROP PROCEDURE [sp_PayType_xpoView_insert]
GO
DROP VIEW [PayType_xpoView]
GO

DROP TRIGGER [t_PersonalServicesExpense_xpoView_delete]
GO
DROP TRIGGER [t_PersonalServicesExpense_xpoView_update]
GO
DROP TRIGGER [t_PersonalServicesExpense_xpoView_insert]
GO
DROP PROCEDURE [sp_PersonalServicesExpense_xpoView_delete]
GO
DROP PROCEDURE [sp_PersonalServicesExpense_xpoView_update]
GO
DROP PROCEDURE [sp_PersonalServicesExpense_xpoView_insert]
GO
DROP VIEW [PersonalServicesExpense_xpoView]
GO

DROP TRIGGER [t_PhilHealth_xpoView_delete]
GO
DROP TRIGGER [t_PhilHealth_xpoView_update]
GO
DROP TRIGGER [t_PhilHealth_xpoView_insert]
GO
DROP PROCEDURE [sp_PhilHealth_xpoView_delete]
GO
DROP PROCEDURE [sp_PhilHealth_xpoView_update]
GO
DROP PROCEDURE [sp_PhilHealth_xpoView_insert]
GO
DROP VIEW [PhilHealth_xpoView]
GO

DROP TRIGGER [t_SSS_xpoView_delete]
GO
DROP TRIGGER [t_SSS_xpoView_update]
GO
DROP TRIGGER [t_SSS_xpoView_insert]
GO
DROP PROCEDURE [sp_SSS_xpoView_delete]
GO
DROP PROCEDURE [sp_SSS_xpoView_update]
GO
DROP PROCEDURE [sp_SSS_xpoView_insert]
GO
DROP VIEW [SSS_xpoView]
GO

DROP TRIGGER [t_WageType_xpoView_delete]
GO
DROP TRIGGER [t_WageType_xpoView_update]
GO
DROP TRIGGER [t_WageType_xpoView_insert]
GO
DROP PROCEDURE [sp_WageType_xpoView_delete]
GO
DROP PROCEDURE [sp_WageType_xpoView_update]
GO
DROP PROCEDURE [sp_WageType_xpoView_insert]
GO
DROP VIEW [WageType_xpoView]
GO

DROP TRIGGER [t_LGUConfig_xpoView_delete]
GO
DROP TRIGGER [t_LGUConfig_xpoView_update]
GO
DROP TRIGGER [t_LGUConfig_xpoView_insert]
GO
DROP PROCEDURE [sp_LGUConfig_xpoView_delete]
GO
DROP PROCEDURE [sp_LGUConfig_xpoView_update]
GO
DROP PROCEDURE [sp_LGUConfig_xpoView_insert]
GO
DROP VIEW [LGUConfig_xpoView]
GO

DROP TRIGGER [t_Batch_xpoView_delete]
GO
DROP TRIGGER [t_Batch_xpoView_update]
GO
DROP TRIGGER [t_Batch_xpoView_insert]
GO
DROP PROCEDURE [sp_Batch_xpoView_delete]
GO
DROP PROCEDURE [sp_Batch_xpoView_update]
GO
DROP PROCEDURE [sp_Batch_xpoView_insert]
GO
DROP VIEW [Batch_xpoView]
GO

DROP TRIGGER [t_TaxCode_xpoView_delete]
GO
DROP TRIGGER [t_TaxCode_xpoView_update]
GO
DROP TRIGGER [t_TaxCode_xpoView_insert]
GO
DROP PROCEDURE [sp_TaxCode_xpoView_delete]
GO
DROP PROCEDURE [sp_TaxCode_xpoView_update]
GO
DROP PROCEDURE [sp_TaxCode_xpoView_insert]
GO
DROP VIEW [TaxCode_xpoView]
GO

DROP TRIGGER [t_SalaryGrade_xpoView_delete]
GO
DROP TRIGGER [t_SalaryGrade_xpoView_update]
GO
DROP TRIGGER [t_SalaryGrade_xpoView_insert]
GO
DROP PROCEDURE [sp_SalaryGrade_xpoView_delete]
GO
DROP PROCEDURE [sp_SalaryGrade_xpoView_update]
GO
DROP PROCEDURE [sp_SalaryGrade_xpoView_insert]
GO
DROP VIEW [SalaryGrade_xpoView]
GO

DROP TRIGGER [t_PHIC_xpoView_delete]
GO
DROP TRIGGER [t_PHIC_xpoView_update]
GO
DROP TRIGGER [t_PHIC_xpoView_insert]
GO
DROP PROCEDURE [sp_PHIC_xpoView_delete]
GO
DROP PROCEDURE [sp_PHIC_xpoView_update]
GO
DROP PROCEDURE [sp_PHIC_xpoView_insert]
GO
DROP VIEW [PHIC_xpoView]
GO

DROP TRIGGER [t_Agencies_xpoView_delete]
GO
DROP TRIGGER [t_Agencies_xpoView_update]
GO
DROP TRIGGER [t_Agencies_xpoView_insert]
GO
DROP PROCEDURE [sp_Agencies_xpoView_delete]
GO
DROP PROCEDURE [sp_Agencies_xpoView_update]
GO
DROP PROCEDURE [sp_Agencies_xpoView_insert]
GO
DROP VIEW [Agencies_xpoView]
GO


*/

