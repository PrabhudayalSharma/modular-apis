CREATE PROCEDURE [dbo].[usp_clmGetAllClaimServiceLines]
(
	@ClaimId INT = 0
)
AS
BEGIN
	-- Claims
	SELECT	clm.[ClaimId]
			, clm.[DOS]
			, [dbo].[udf_DecryptText](ci.[Guid], ci.[FirstName]) AS [pat_name_f]
			, [dbo].[udf_DecryptText](ci.[Guid], ci.[LastName]) AS [pat_name_l]
			, [dbo].[udf_DecryptText](ci.[Guid], ci.[MiddleInitail]) AS [pat_name_m]
			, ci.[GenderExpressionId] AS [pat_sex]
			, CAST([dbo].[udf_DecryptText](ci.[Guid], ci.[DOB]) AS DATE) AS [pat_dob]
			, caci.[PrimaryAddress] AS [pat_addr_1]
			, [dbo].[udf_DecryptText](caci.[Guid], caci.[CityName]) AS [pat_city]
			, ci_state.[StateShortName] AS [pat_state]
			, caci.[StateId]
			, [dbo].[udf_DecryptText](caci.[Guid], caci.[ZipCode]) AS [pat_zip]
			, omi.[TaxIdOrSSN]
			, omi.[FirstName] AS [prov_name_f]
			, omi.[LastName] AS [prov_name_l]
			, omi.[MiddleName] AS [prov_name_m]
			, omec.[NPI] AS [prov_npi]
			, omci.[StreetAddress]
			, omci.[City]
			, omci.[ZipCode]
			, omec.[NPI]
			, ciasi.[InsuranceID] AS [ins_number]
			, ciasi.[InsuranceCompanyId]
			, ipd.[RelationshipId] AS [relation]
			, ISNULL(rel.[pat_rel], '18') AS [pat_rel]
			, [dbo].[udf_DecryptText](ipd.[Guid], ipd.[InsuredPersonAddress]) as [ins_addr_1]
			, ip_state.[StateShortName] as [ins_state]
			, ipd.[StateId] as [ins_stateId]
			, [dbo].[udf_DecryptText](ipd.[Guid], ipd.[InsuredPersonLastName]) as [ins_name_l]
			, [dbo].[udf_DecryptText](ipd.[Guid], ipd.[ZipCode]) as [ins_zip]
			, ipd.[InsuredPersonBirthDate] as [ins_dob]
			, [dbo].[udf_DecryptText](ipd.[Guid], ipd.[InsuredPersonFirstName]) as [ins_name_f]
			, [dbo].[udf_DecryptText](ipd.[Guid], ipd.[InsuredPersonMiddleName]) as [ins_name_m]
			, ipd.[InsuredPersonGenderId] as [ins_sex]
			, [dbo].[udf_DecryptText](ipd.[Guid], ipd.[CityName]) as [ins_city]
			, ofsi.[TaxId] AS [bill_taxid]
			, ofsi.[StreetAddress1] AS [bill_addr_1]
			, ofsi.[City] AS [bill_city]
			, fi_state.[StateShortName] AS [bill_state]
			, ofsi.[State] as [bill_stateId]
			, ofsi.[ZipCode] AS [bill_zip]
			, ofsi.[NPI2] AS [bill_npi]
			, ofsi.[PracticeName] as [bill_name]
	FROM	[clm].[Claims] clm
			JOIN [pat].[ClientInfo] ci
				ON ci.[ClientId] = clm.[PatientId]
				AND ci.[IsActive] = 1
				AND ci.[IsDeleted] = 0
			LEFT JOIN [Org].[OrgFacilitiesSetupInfo] ofsi
				ON ofsi.[OrganizationId] = clm.[OrganizationId]
				AND ofsi.[IsActive] = 1
				AND ofsi.[IsDeleted] = 0
			INNER JOIN [Org].[OrgMemberInfo] omi
				ON omi.[OrgMemberId] = clm.[ProviderId]
				AND omi.[IsActive] = 1
				AND omi.[IsDeleted] = 0
			INNER JOIN [Org].[OrgMemberContactInfo] omci
				ON omci.[OrgMemberId] = omi.[OrgMemberId]
				AND omci.[IsActive] = 1
				AND omci.[IsDeleted] = 0
			INNER JOIN [Org].[OrgMemberEducationAndCred] omec
				ON omec.[OrgMemberId] = omi.[OrgMemberId]
				AND omec.[IsActive] = 1
				AND omec.[IsDeleted] = 0
			INNER JOIN [pat].[ClientInsuranceAndSubscriberInfo] ciasi
				ON ciasi.[ClientInsuranceAndSubscriberInfoId] = clm.[PatientInsuranceId]
				AND ciasi.[IsActive] = 1
				AND ciasi.[IsDeleted] = 0
			-- There must be at least one service line
			INNER JOIN [clm].[ClaimServiceLine] csl
				ON csl.[ClaimId] = clm.[ClaimId]
				AND csl.[IsPrimary] = 1
				AND csl.[IsActive] = 1
				AND csl.[IsDeleted] = 0
			LEFT JOIN [pat].[InsuredPersonDetails] ipd
				ON ciasi.[ClientInsuranceAndSubscriberInfoId] = ipd.[ClientInsuranceAndSubscriberInfoId]
				AND ipd.[IsActive] = 1
				AND ipd.[IsDeleted] = 0
			OUTER APPLY
			(
				SELECT	TOP 1 x.*
				FROM	[pat].[ClientAddressContactInfo] x
				WHERE	ci.ClientId = x.[ClientId]
						AND x.[IsDeleted] = 0
						AND x.[IsActive] = 1
			) caci
			OUTER APPLY
			(
				SELECT	TOP 1 x.[StateShortName]
				FROM	[mst].[MasterState] x
				WHERE	x.[StateId] = caci.StateId
			) ci_state
			OUTER APPLY
			(
				SELECT	TOP 1 x.[StateShortName]
				FROM	[mst].[MasterState] x
				WHERE	x.[StateId] = ipd.[StateId]
			) ip_state
			OUTER APPLY
			(
				SELECT	TOP 1 x.[StateShortName]
				FROM	[mst].[MasterState] x
				WHERE	x.[StateId] = ofsi.[State]
			) fi_state
			OUTER APPLY
			(
				SELECT	TOP 1 
						CASE
							WHEN x.[RelationshipName] = 'Self' THEN '18'
							WHEN x.[RelationshipName] = 'Parent' THEN '19'
							WHEN x.[RelationshipName] = 'Spouse' THEN '01'
							ELSE '18'
						END [pat_rel]
				FROM	[mst].[MasterRelationship] x
				WHERE	x.[RelationshipID] = ipd.[RelationshipId]
			) rel
	WHERE	clm.[ClaimId] = @ClaimId
			AND clm.[IsActive] = 1
			AND clm.[IsDeleted] = 0
			AND omi.[IsActive] = 1
			AND omi.[IsDeleted] = 0;

	-- ClaimServiceLine
	SELECT	csl.*
	FROM	[clm].[ClaimServiceLine] csl
	WHERE	csl.[IsDeleted] = 0
			AND csl.[IsActive] = 1
			AND csl.[IsPrimary] = 1
			AND csl.[ClaimId] = @ClaimId;

	-- Provider details
	SELECT	TOP 1 omi.[TaxIdOrSSN]
			, omci.[StreetAddress]
			, omci.[City]
			, omci.[ZipCode]
			, omec.[NPI]
			, cisi.[InsuranceID]
	FROM	[org].[OrgMemberInfo] omi
			JOIN [org].[OrgMemberContactInfo] omci
				ON omi.[OrgMemberId] = omci.[OrgMemberId]
				AND omci.[IsDeleted] = 0
				AND omci.[IsActive] = 1
			JOIN [clm].[Claims] clm
				ON omi.[OrgMemberId] = clm.[ProviderId]
				AND clm.[IsDeleted] = 0
				AND clm.[IsActive] = 1
			JOIN [pat].[ClientInsuranceAndSubscriberInfo] cisi
				ON clm.[PatientId] = cisi.[ClientId]
				AND cisi.[IsDeleted] = 0
				AND cisi.[IsActive] = 1
			JOIN [org].[OrgMemberEducationAndCred] omec
				ON omi.[OrgMemberId] = omec.[OrgMemberId]
				AND omec.[IsDeleted] = 0
				AND omec.[IsActive] = 1
	WHERE	omi.[IsDeleted] = 0
			AND omi.[IsActive] = 1
			AND clm.[ClaimId] = @ClaimId;
END