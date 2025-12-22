CREATE VIEW [dbo].[HcCapsTableRaw_2024]
	AS 
 with hcs as (
             select t1.ClientId, 
                    t1.StartDate, 
                    t4.StartDate as EndDate,
                    coalesce(t2.Cap, 0) as Cap,
                    t1.HcStatusId
             from ClientHcStatuses as t1
             join HcStatuses as t2 on t1.HcStatusId = t2.Id
             outer apply (
                    select top 1 startdate from ClientHcStatuses as t3 
                    where t3.ClientId = t1.ClientId and t3.StartDate > t1.StartDate
                    order by t3.StartDate
             ) as t4
       ), fs as (
             select * from
             (
                    select 
                           s.ClientId, fl.HcHoursLimit, fl.SubstractGovHours, s.FunctionalityLevelId,
                           cast(s.StartDate as date) as StartDate, 
                           cast((select min(startdate) from FunctionalityScores as e where s.clientid = e.clientid and s.StartDate < e.StartDate) as date) as EndDate
                    from FunctionalityScores as s
                    join FunctionalityLevels as fl on s.functionalitylevelid = fl.id
             ) as fs1
       ),
       ghc as(
             select gov1.ClientId, gov1.Value, 
             cast(gov1.StartDate as date) as StartDate, 
             cast((select min(gov2.StartDate) from GovHcHours as gov2 where gov1.ClientId = gov2.ClientId and gov1.StartDate < gov2.StartDate) as date) as EndDate
             from GovHcHours as gov1
       ),
       hcep as (
             select ClientId, 
                    cast(StartDate as date) as StartDate,
                    cast(EndDate as date) as EndDate
                    from HomeCareEntitledPeriod 
       ),
       gfh as(
             select gf1.ClientId, gf1.Value,
             cast(gf1.StartDate as date) as StartDate,
             cast((select min(gf2.StartDate) from GrandfatherHours as gf2 where gf1.ClientId = gf2.ClientId and gf1.StartDate < gf2.StartDate) as date) as EndDate
             from GrandfatherHours as gf1 
			 
       ),
       c as (
             select clients.Id as ClientId, a.GroupId as AgencyGroupId,
                    cast(JoinDate as date) as JoinDate,
                    cast(LeaveDate as date)    as LeaveDate,
					LeaveReasonId,
                    cast(DeceasedDate as date) as DeceasedDate,
                    MAFDate, MAF105Date
					,Has2Date  --by IZ
                    --,GfHours 
             from dbo.Clients join dbo.Agencies as a on dbo.clients.AgencyId = a.Id
       ),
    combined as (
        select distinct ClientId
            ,AgencyGroupId
            ,JoinDate
            ,LeaveDate
            ,DeceasedDate
                    ,SubstractGovHours --added by Lena
            ,FunctionalityLevelId
            ,FSHours
            ,HasStatusId
            ,HasHours
            ,GovHours
            ,gfhours
			,gfstartdate --29
			,gfenddate  --29
            ,MAFDate
            ,MAF105Date
			,HAS2Date --by IZ
            ,StartDate
            ,EndDate
        from (
            select c.ClientId as ClientId, c.AgencyGroupId,
                    c.JoinDate,
                    c.LeaveDate,
                    c.DeceasedDate,
                    fs.SubstractGovHours,
                    fs.FunctionalityLevelId,
            fs.HcHoursLimit as FSHours,
            hcs.HcStatusId as HasStatusId,
            hcs.Cap as HasHours,
                    ghc.Value as GovHours,
                    gfh.Value as gfhours,
					gfh.StartDate as gfstartdate, --29
					gfh.EndDate as gfenddate,	--29
            mafdate, maf105date,
			has2date, --by IZ
                    (select max(mxsd.StartDate) from (
                                                                   select fs.startDate as StartDate union
                                                                   select hcs.StartDate union
                                                                   select hcep.startDate union
                                                                   select ghc.StartDate union
                                                                   --select gfh.StartDate union
																   --select c.MAFDate union
																   --select c.MAF105Date union
                                                                   select c.JoinDate ) as mxsd
                    ) as StartDate,
                    (select min(mxsd.EndDate) from (
                                                                   select fs.EndDate as EndDate union
                                                                   select hcs.EndDate union
                                                                   select hcep.EndDate union
                                                                   select ghc.EndDate union
                                                                   select gfh.EndDate union
                                                                   select 
																   case when c.DeceasedDate is not null then DATEADD(day, (4 * 7) + 1, c.DeceasedDate) 
																   else case when c.LeaveDate is not null and c.LeaveReasonId <> 1 then DATEADD(day, 1, c.LeaveDate) 
																   else case when c.LeaveDate is not null and c.LeaveReasonId = 1 then null --LK add case for moved away clients still recieve CFS and level changed if it was updated after leaved date
																   else c.LeaveDate end end end)as mxsd
                    ) as EndDate
                    from c
                  join hcep on hcep.clientid=c.ClientId
					
                     join hcs on c.Clientid = hcs.clientid and (
                           (hcep.EndDate is null and hcs.EndDate is null) or
                           (hcep.EndDate is null or isnull(hcep.EndDate,'') > hcs.StartDate) or  --29
                           (hcs.EndDate is null or isnull(hcs.EndDate,'') > hcep.StartDate)  --29
                   )
					 --cast(t.StartDate as date)
                    join fs on c.Clientid = fs.clientid and (
                           (hcep.EndDate is null and fs.EndDate is null) or
                           (hcep.EndDate is null or isnull(hcep.EndDate,'') > fs.StartDate) or --29
                          (fs.EndDate is null or isnull(fs.EndDate,'') > hcep.StartDate)  --29
                    )--
					--)1.24 LK updated to be left outer join to show HAS4 clients
                  left outer join ghc on c.ClientId  = ghc.ClientId and (
                           (hcep.EndDate is null and ghc.EndDate is null) or
                           (hcep.EndDate is null or isnull(hcep.EndDate,'') > ghc.StartDate) or --29
                           (ghc.EndDate is null or isnull(ghc.EndDate,'') > hcep.StartDate) --29
                    )
					
                    left outer join gfh on gfh.ClientId =  c.ClientId  and (
				   --full outer join gfh on gfh.ClientId = c.ClientId and (
					
                          (hcep.EndDate is null and gfh.EndDate is null) or
                          (hcep.EndDate is null or isnull(hcep.EndDate,'') > gfh.StartDate) or  --29
                          (gfh.EndDate is null or isnull(gfh.EndDate,'')  > hcep.StartDate ) --29
						 		--EZ
                    )
        ) 
		as t
		

        where EndDate is null or isnull(EndDate,'') > isnull(StartDate,'')
		
    ),
    mafSplits as (
        select  ClientId
            ,AgencyGroupId
            ,JoinDate
            ,LeaveDate
            ,DeceasedDate
            ,FunctionalityLevelId
            ,SubstractGovHours --added by Lena
            ,FSHours
            ,HasStatusId
            ,HasHours
            ,GovHours
            ,gfhours
			,gfstartdate
			,gfenddate
            ,MAFDate
            ,MAF105Date
			,HAS2Date -- by IZ
            ,(select max(StartDate) from (select t.StartDate union select maf.StartDate union select Maf105.StartDate union select Has2.StartDate union select GF2.StartDate  ) as maxt) as StartDate
            ,(select min(EndDate) from (select t.EndDate union select maf.EndDate union select Maf105.EndDate union select Has2.EndDate union select GF2.EndDate ) as maxt) as EndDate
        from combined as t
           --maf & maf105 should split each hc period
            outer apply (
                select StartDate, EndDate, [Value] from (
                    select null as StartDate, MAFDate as EndDate, 0 as [Value]
                    union 
                    select MafDate as StartDate, null as EndDate, 1 as [Value]
                ) as m
                where (t.EndDate is not null and m.StartDate between t.StartDate and t.EndDate)
                    or (t.EndDate is null and t.StartDate < m.StartDate)
                    or (t.EndDate is not null and m.EndDate between t.StartDate and t.EndDate)
                    or (t.EndDate is null and t.StartDate < isnull(m.EndDate, ''))
                
            ) as maf

            outer apply (
                select StartDate, EndDate, [Value] from (
                    select null as StartDate, Maf105Date as EndDate, 0 as [Value]
                    union 
                    select Maf105Date as StartDate, null as EndDate, 1 as [Value]
                ) as m
                where (t.EndDate is not null and m.StartDate between t.StartDate and t.EndDate)
                    or (t.EndDate is null and t.StartDate < m.StartDate)
                    or (t.EndDate is not null and m.EndDate between t.StartDate and t.EndDate)
                    or (t.EndDate is null and t.StartDate < isnull(m.EndDate, ''))
            ) as Maf105
			 outer apply ( --byIZ
                select StartDate, EndDate, [Value] from (
                    select null as StartDate, Has2Date as EndDate, 0 as [Value]
                    union 
                    select Has2Date as StartDate, null as EndDate, 1 as [Value]
                ) as m
                where (t.EndDate is not null and m.StartDate between t.StartDate and t.EndDate)
                    or (t.EndDate is null and t.StartDate < m.StartDate)
                    or (t.EndDate is not null and m.EndDate between t.StartDate and t.EndDate)
                    or (t.EndDate is null and t.StartDate < m.EndDate)
            ) as Has2
			outer apply ( --29
                select StartDate, EndDate, [Value] from (
                    select null as StartDate, gfstartdate as EndDate, 0 as [Value]
                    union 
                    select gfstartdate as StartDate, null as EndDate, 1 as [Value]
                ) as m
                where (t.EndDate is not null and m.StartDate between t.StartDate and t.EndDate)
                    or (t.EndDate is null and t.StartDate <m.StartDate)
                    or (t.EndDate is not null and m.EndDate between t.StartDate and t.EndDate)
                    or (t.EndDate is null and t.StartDate < m.EndDate)
            ) as GF2

    )
    ,mafs as (
        select t.ClientId
            ,t.HasStatusId
                    ----Mike code
            --,case when startdate < MAFDate then 0 else 1 end as Maf
            --,case when StartDate < MAF105Date then 0 else 1 end as Maf105
                    ---Elvira changed:
                    ,case when Isnull(MAFDate,'') = '' then 0
                             when startdate < MAFDate then 0 
                             else 1 end as Maf
            ,case when Isnull(MAF105Date,'') = '' then 0
                             when StartDate < isnull(MAF105Date,'') then 0 else 1 end as Maf105
			-- ,case when Isnull(Has2Date,'') = '' then 0  --by IZ
                            -- when StartDate < isnull(Has2Date,'') then 0 else 1 end as Has
            ,case when Isnull(Has2Date,'') = '' then 0 
							when StartDate < isnull(Has2Date,'') then 0 else 1 end as Has2 --by LK
                              --else 1 end as Has2
				
                    --
            ,t.FSHours
            ,t.GovHours
			,case when Isnull(t.gfstartdate,'') = '' then 0 
							when StartDate < isnull(gfstartdate,'') then 0 else t.gfhours end as gfhours --29
            --,t.gfhours
            ,t.HasHours
            ,t.FunctionalityLevelId
                    ,t.SubstractGovHours --added by Lena
            ,t.StartDate
            ,t.EndDate
            ,t.AgencyGroupId
            ,t.JoinDate
            ,t.LeaveDate
            ,t.DeceasedDate
			,t.gfstartdate
			,t.gfenddate
			--,t.HAS2Date
        from mafSplits as t
        where t.EndDate is null or t.StartDate < t.EndDate

    )
    , hccaps as 
    (
        select t.*,
            CASE --this has to go to the top ez
				--#14      has: Any            fs: 150 or 168             maf: Yes or No           maf105: Yes or Not         gf: none
                --9 hours assigned, no subtraction of gov HC hours
				 when FunctionalityLevelId in (29, 30) and isnull(gfhours,0) = 0 then
                    9
                --#1 has: 1       fs: any             maf: Yes or No             maf105: Yest        gf: any
                --Functionality is dominant, subtract government homecare hours
                when HasStatusId = 1 and MAF105 = 1 and FunctionalityLevelId not in (32, 33, 34) then --555
                    FsHours - GovHours

				when HasStatusId = 1 and MAF = 1 and MAF105 = 0 and FunctionalityLevelId not in(32, 33, 34) then --111
                    (select min([value]) from (select 105 as [value] union select FsHours) as maxt) - iif(SubstractGovHours = 1,GovHours,0) --changed by Elvira from GovHours according to Ali
				
				when HasStatusId = 1 and MAF = 0 and MAF105 = 0 and FunctionalityLevelId not in(32, 33, 34) then --111 
                   (select min([value]) from (select 40 as [value] union select FsHours) as maxt) - GovHours --- iif(SubstractGovHours = 1,GovHours,0) --- GovHours   
                --#2 has: 1       fs: any             maf: Yes             maf105: Not         gf: any
                --Functionality is dominant but capped at 105 hours, subtract government homecare hours

				 --April 2022 changes
			     --Per Adam 04.2022
				-- ___________________________________________________________________
				 --DAF 4 with a MAF and/or MAF 105+, they are allowed 84 hours (less government hours)
                when HasStatusId = 1 and MAF = 1 and MAF105 = 0 and FunctionalityLevelId = 32 then --111
				(select 84 as [value] ) - iif(SubstractGovHours = 1,GovHours,0)
				 when HasStatusId = 1 and MAF = 1 and MAF105 = 1 and FunctionalityLevelId = 32 then --111
				(select 84 as [value] ) - iif(SubstractGovHours = 1,GovHours,0)
				 when HasStatusId = 1 and MAF = 0 and MAF105 = 1 and FunctionalityLevelId = 32 then --111
				(select 84 as [value] ) - iif(SubstractGovHours = 1,GovHours,0)

				--DAF 5 with a MAF and or MAF 105+, they are allowed 105 hours (less government hours)
				 when HasStatusId = 1 and MAF = 1 and MAF105 = 0 and FunctionalityLevelId = 33 then --111
				(select 105 as [value] ) - iif(SubstractGovHours = 1,GovHours,0)
				 when HasStatusId = 1 and MAF = 1 and MAF105 = 1 and FunctionalityLevelId = 33 then --111
				(select 105 as [value] ) - iif(SubstractGovHours = 1,GovHours,0)
				 when HasStatusId = 1 and MAF = 0 and MAF105 = 1 and FunctionalityLevelId = 33 then --111
				(select 105 as [value] ) - iif(SubstractGovHours = 1,GovHours,0)

				--DAF 6 with a MAF 105+, they are allowed 168 hours (less government hours), with only a MAF, they are allowed 105 hours (less government hours)
				 when HasStatusId = 1 and MAF = 0 and MAF105 = 1 and FunctionalityLevelId = 34 then --111
				(select 168 as [value] ) - iif(SubstractGovHours = 1,GovHours,0)
				 when HasStatusId = 1 and MAF = 1 and MAF105 = 0 and FunctionalityLevelId = 34 then --111
				(select 105 as [value] ) - iif(SubstractGovHours = 1,GovHours,0)
				 when HasStatusId = 1 and MAF = 1 and MAF105 = 1 and FunctionalityLevelId = 34 then --111
				(select 168 as [value] ) - iif(SubstractGovHours = 1,GovHours,0)
				--For DAF 4, 5 and 6 with no MAF nor MAF 105+, they are allowed 40 hours (less government hours)
				 when HasStatusId = 1 and MAF = 0 and MAF105 = 0 and FunctionalityLevelId in (32, 33, 34) then --111 
                   (select 40 ) - GovHours
                 -- (select min([value]) from (select 105 as [value] union select FsHours) as maxt) - iif(SubstractGovHours = 1,GovHours,0) --changed by Elvira from GovHours according to Ali
                --#3 has: 1       fs: any             maf: No              maf105: Not         gf: any
                --Functionality is dominant but capped at 40 hours, subtract government homecare hours
                when HasStatusId = 1 and MAF = 0 and MAF105 = 0 then --111 
                   (select min([value]) from (select 40 as [value] union select FsHours) as maxt) - GovHours --- iif(SubstractGovHours = 1,GovHours,0) --- GovHours
					
				--when HasStatusId = 2 and FunctionalityLevelId  = 6 and maf105 = 1  and HAS2 = 1   then --by IZ
				  when HasStatusId = 2 and FunctionalityLevelId  = 34   and HAS2 = 1   then  --by LK
                 (select min([value]) from (select 168 as [value] union select FsHours) as maxt) - iif(SubstractGovHours = 1,GovHours,0)
                           ----Mike code
                ----#4     has: 2       fs: Any             maf: Yes or No             maf105: Yes or Not         gf: none
                ----Functionality is dominant but capped at 40 hours, subtract government homecare hours
                --when HasStatusId = 2 and isnull(gfhours,0) = 0 then
                           ----Elvira changed: took out #4 and added #4a and #4b
                           --#4a  has: 2       fs: Any             maf: No             maf105: No          gf: none
						   --Functionality is dominant but capped at 40 hours, subtract government homecare hours LenaK 105
                --when HasStatusId = 2 and FunctionalityLevelId  = 34 and isnull(gfhours,0) = 0 and MAF = 0 and MAF105 = 0  then
				--(select min([value]) from (select 105 as [value] union select FsHours) as maxt) - iif(SubstractGovHours = 1,GovHours,0)
                --Functionality is dominant but capped at 40 hours, subtract government homecare hours
                when HasStatusId = 2 and isnull(gfhours,0) = 0 and MAF = 0 and MAF105 = 0  then --222
               (select min([value]) from (select 40 as [value] union select FsHours) as maxt) - iif(SubstractGovHours = 1,GovHours,0) --changed by Elvira from GovHours according to Ali
								--Chanhged by LenaK 105
								--28 -- (select min([value]) from (select 105 as [value] union select FsHours) as maxt) - iif(SubstractGovHours = 1,GovHours,0)
                           --#4b  has: 2       fs: Any             maf: Yes or             maf105: Yes         gf: none
                --Functionality is dominant but capped at 40 hours, subtract government homecare hours
                when HasStatusId = 2 and isnull(gfhours,0) = 0 and (MAF = 1 or MAF105 = 1) and FunctionalityLevelId not in (32, 33, 34) then    -- what's changed:if maf and/or maf105 , then 56 according to Ali; LenaK 105; LenaK 84, Feb2022
                  (select min([value]) from (select 84 as [value] union select FsHours) as maxt) - iif(SubstractGovHours = 1,GovHours,0) --changed by Elvira from GovHours according to Ali
                           ----Mike code
                ----#5     has: 2       fs: any             maf: Yes or No             maf105: Yes or Not         gf: < 40
                ----Functionality is dominant but capped at 40 hours, subtract government homecare hours
                --when HasStatusId = 2 and gfhours < 40 then
                --    (select min([value]) from (select 40 as [value] union select FsHours) as maxt) - GovHours
                           ----Elvira changed: took out #5 and added #5a and #5b
                           --#5a  has: 2       fs: any             maf: No             maf105: No          gf: < 40
                --Functionality is dominant but capped at 40 hours, subtract government homecare hours
                when HasStatusId = 2 and gfhours < 40 and FunctionalityLevelId not in (32, 33, 34) then 
                    (select min([value]) from (select 40 as [value] union select FsHours) as maxt) - iif(SubstractGovHours = 1,GovHours,0) --changed by Elvira from GovHours according to Ali
                           --#5b  has: 2       fs: any             maf: Yes or             maf105: Yes         gf: < 40
                --Functionality is dominant but capped at 56 hours, subtract government homecare hours; LenaK 105; LenaK 84
                when HasStatusId = 2 and gfhours <= 84 and (MAF = 1 or MAF105 = 1) and FunctionalityLevelId not in(32, 33, 34) then --333 -- what's changed:if maf and/or maf105 , then 56 and gfhours < 56, not gfhours < 40 according to Ali  ---need <= instead of < ez
                    (select min([value]) from (select 84 as [value] union select FsHours) as maxt) - iif(SubstractGovHours = 1,GovHours,0) --changed by Elvira from GovHours according to Ali
                --#6 has: 2       fs: any             maf: no              maf105: not         gf: > 40
                --GF Hours is dominant but capped at 40 hours, subtract government homecare hours
                when HasStatusId = 2 and maf = 0 and maf105 = 0  and gfhours > 40 then --444
                    (select min([value]) from (select 40 as [value] union select gfhours) as maxt) - iif(SubstractGovHours = 1,GovHours,0) --changed by Elvira from GovHours according to Ali
                --#7 has: 2       fs: any             maf: yes             maf105: not         gf: > 40
                --GF Hours is dominant but capped at 105 hours, subtract government homecare hours
                           ----Mike code
                           ----when HasStatusId = 2 and  maf = 1 and maf105 = 0 and gfhours > 40 then
                           ----Elvira changed:
                when HasStatusId = 2 and  maf = 1 and maf105 = 0 and gfhours > 84 and FunctionalityLevelId  not in (32,33, 34) then  --what's changed:gfhours > 56 according to Ali; LenaK 105; LenaK 84
                   (select min([value]) from (select 84 as [value] union select gfhours) as maxt) - iif(SubstractGovHours = 1,GovHours,0) --changed by Elvira from GovHours according to Ali
                --#8 has: 2       fs: any             maf: Yes or No             maf105: yes         gf: > 56
                --GF Hours is dominant, subtract government homecare hours
                           ----Mike code
                   --        ----when HasStatusId = 2 and maf105 = 1 and gfhours > 40 then
                           ----Elvira changed:
                when HasStatusId = 2 and maf105 = 1 and gfhours > 84 and FunctionalityLevelId not in(32, 33, 34)  then   -- what's changed:and gfhours > 56, not gfhours > 40 according to Ali; Lenak 105; LenaK 84
                gfhours - GovHours
					-- (select min([value]) from (select 56 as [value] union select FsHours) as maxt) - iif(SubstractGovHours = 1,GovHours,0)
                           ----Mike code, Elvira combined with #10
                --#9 has: 3       fs: Any             maf: Yes or No             maf105: Yes or Not         gf: No
                --Functionality is dominant but capped at 25 hours, subtract government homecare hours
                --when HasStatusId = 3 and maf105 = 1 and coalesce(gfhours,0) = 0 then
               --    (select min([value]) from (select 25 as [value] union select fshours) as maxt) - GovHours
                --#10      has: 3       fs: any             maf: Yes or No             maf105: Yes or Not         gf: < 25
                --Functionality is dominant but capped at 25 hours, subtract government homecare hours

				--For 2024:
			   --HAS3
			   --Lena Kunisky changed
			   
			    when HasStatusId = 3 and FunctionalityLevelId = 25 then 
			   (select min([value]) from (select 4 as [value] union select fshours) as maxt) - iif(SubstractGovHours = 1 and GovHours is not null,GovHours,0) --- iif(SubstractGovHours = 1,GovHours,0) 
				-- when HasStatusId = 3 and FunctionalityLevelId = 25 and fshours <> 4 then  
				--(select min([value]) from (select 4 as [value] union select fshours) as maxt) - iif(SubstractGovHours = 1,GovHours,0) 
				
              
                when HasStatusId = 3 and FunctionalityLevelId = 26 then --555
                (select min([value]) from (select 10 as [value] union select fshours) as maxt) - iif(SubstractGovHours = 1 and GovHours is not null,GovHours,0) 

                when HasStatusId = 3 and FunctionalityLevelId = 27 then --666 
                   (select min([value]) from (select 25 as [value] union select fshours) as maxt) - iif(SubstractGovHours = 1 and GovHours is not null,GovHours,0) 

                when HasStatusId = 3 and FunctionalityLevelId in (32, 33, 34) and  maf = 0 and maf105 = 0 then --444--777
                   (select min([value]) from (select 40 as [value] union select fshours) as maxt) - iif(SubstractGovHours = 1 and GovHours is not null,GovHours,0)
			   
			    when HasStatusId = 3 and FunctionalityLevelId in (32, 33, 34) and  maf = 1 and maf105 = 0  then --444--777
                   (select min([value]) from (select 63 as [value] union select fshours) as maxt) - iif(SubstractGovHours = 1 and GovHours is not null,GovHours,0)

                 when HasStatusId = 3 and FunctionalityLevelId in (32, 33, 34) and  maf = 0 and maf105 = 1  then --444--777
                   (select min([value]) from (select 63 as [value] union select fshours) as maxt) - iif(SubstractGovHours = 1 and GovHours is not null,GovHours,0)

                  when HasStatusId = 3 and FunctionalityLevelId in (32, 33, 34) and  maf = 1 and maf105 = 1  then --444--777
                   (select min([value]) from (select 63 as [value] union select fshours) as maxt) - iif(SubstractGovHours = 1 and GovHours is not null,GovHours,0)
                           ----Mike code
                           ----when HasStatusId = 3 and gfhours < 25 then
                           ----Elvira changed:
                when HasStatusId = 3 and coalesce(gfhours,0) < 25 and FunctionalityLevelId in (32, 33, 34) and  maf = 0 and maf105 = 0  then
				 (select min([value]) from (select 40 as [value] union select fshours) as maxt) - iif(SubstractGovHours = 1,GovHours,0)
				 
				 when HasStatusId = 3 and coalesce(gfhours,0) < 25 and FunctionalityLevelId in (32, 33, 34) and  maf = 1 and maf105 = 0  then
				 (select min([value]) from (select 63 as [value] union select fshours) as maxt) - iif(SubstractGovHours = 1,GovHours,0)

				  when HasStatusId = 3 and coalesce(gfhours,0) < 25 and FunctionalityLevelId in (32, 33, 34) and  maf = 0 and maf105 = 1  then
				 (select min([value]) from (select 63 as [value] union select fshours) as maxt) - iif(SubstractGovHours = 1,GovHours,0)

				  when HasStatusId = 3 and coalesce(gfhours,0) < 25 and FunctionalityLevelId in (32, 33, 34) and  maf = 1 and maf105 = 1  then
				 (select min([value]) from (select 63 as [value] union select fshours) as maxt) - iif(SubstractGovHours = 1,GovHours,0)
                                 ----Mike code
                                 ----(select min([value]) from (select 40 as [value] union select fshours) as maxt) - GovHours
                                 ----Elvira changed:
				when HasStatusId = 3 and coalesce(gfhours,0) < 25 and FunctionalityLevelId = 27 then
                    (select min([value]) from (select 25 as [value] union select fshours) as maxt) - iif(SubstractGovHours = 1,GovHours,0) --changed by Elvira from GovHours according to Ali -- what's changed:should be 25, not 40 acording to Ali

                when HasStatusId = 3 and coalesce(gfhours,0) < 25 and FunctionalityLevelId = 26 then
                    (select min([value]) from (select 10 as [value] union select fshours) as maxt) - iif(SubstractGovHours = 1,GovHours,0)

				when HasStatusId = 3 and coalesce(gfhours,0) < 25 and FunctionalityLevelId = 25 then
                    (select min([value]) from (select 4 as [value] union select fshours) as maxt) - iif(SubstractGovHours = 1,GovHours,0)
                --#11      has: 3       fs: any             maf: no              maf105: not         gf: > 25
                ---GF Hours is dominant but capped at 40 hours, subtract government homecare hours
                when HasStatusId = 3 and maf = 0 and maf105 = 0 and gfhours > 25 then --555
                    (select min([value]) from (select 40 as [value] union select gfhours) as maxt) - iif(SubstractGovHours = 1,GovHours,0) --changed by Elvira from GovHours according to Ali
                --#12      has: 3       fs: any             maf: yes             maf105: not         gf: > 25
                --GF Hours is dominant but capped at 105 hours, subtract government homecare hours
                when HasStatusId = 3 and  maf = 1 and maf105 = 0 and gfhours > 25 then
                    (select min([value]) from (select 105 as [value] union select gfhours) as maxt) - iif(SubstractGovHours = 1,GovHours,0) --changed by Elvira from GovHours according to Ali
                --#13      has: 3       fs: any             maf: Yes or No             maf105: yest        gf: > 25
                --GF Hours is dominant, subtract government homecare hours
                when HasStatusId = 3 and  maf105 = 1 and gfhours > 25 then 
                               gfhours - iif(SubstractGovHours = 1,GovHours,0) --changed by Elvira from GovHours according to Ali
                 when HasStatusId = 3 and  maf105 = 0 and maf = 0 and gfhours > 25 and gfhours < 40 and FunctionalityLevelId in (32, 33, 34)   then 
                               gfhours - iif(SubstractGovHours = 1,GovHours,0)

				 when HasStatusId = 3 and  maf105 = 0 and maf = 0 and gfhours > 25 and gfhours < 40 and FunctionalityLevelId = 25   then 4

				 when HasStatusId = 3 and  maf105 = 0 and maf = 0 and gfhours > 25 and gfhours < 40 and FunctionalityLevelId = 26   then 10

				 when HasStatusId = 3 and  maf105 = 0 and maf = 0 and gfhours > 25 and gfhours < 40 and FunctionalityLevelId = 27   then 25
                               
               --when (HasStatusId = 2 or HasStatusId = 1) and FunctionalityLevelId  = 32  and (MAF = 1 or MAF105 = 1) then 
			 --  56
			 --April 2022 changes
			 --Per Adam 04.2022
			  --For HAS 2 clients For DAF 4, 5 or 6 with no MAF and/or MAF 105+, the allowable hours are 40 minus government
			  when HasStatusId = 2 and FunctionalityLevelId in (32, 33, 34)  and (MAF = 0 and MAF105 =0 )   then --333
                   (select min([value]) from (select 40 as [value] union select FsHours) as maxt) - iif(SubstractGovHours = 1,GovHours,0)
			 -- when HasStatusId = 2 and FunctionalityLevelId in (32, 33, 34)  and (MAF = 0 and MAF105 =1 )   then 
                   -- (select min([value]) from (select 40 as [value] union select FsHours) as maxt) - iif(SubstractGovHours = 1,GovHours,0)
			 when HasStatusId = 2 and FunctionalityLevelId  = 32  and (MAF = 1 and MAF105 =1 ) and gfhours < 84 then 
		 (select  84  - iif(SubstractGovHours = 1,GovHours,0))
			 when HasStatusId = 2 and FunctionalityLevelId  = 32  and (MAF = 1 and MAF105 =0 ) and gfhours < 84 then --555
				 (select  84  - iif(SubstractGovHours = 1,GovHours,0))
			when HasStatusId = 2 and FunctionalityLevelId  = 32  and (MAF = 1 and MAF105 =1 ) and gfhours > 84 then 
				gfhours
			when HasStatusId = 2 and FunctionalityLevelId  = 32  and (MAF = 0 and MAF105 =1 ) and gfhours = 0 then --555
				 (select 84 as [value]) - iif(SubstractGovHours = 1,GovHours,0) 
			 --Per Adam 04.2022
			 --For DAF Level 5 If Legacy Hours > 84 and <=105, use legacy hours minus Govt Hours
			   when HasStatusId = 2 and FunctionalityLevelId  = 33  and (MAF = 1 and MAF105 =0 ) and (gfhours >84 and gfhours <= 105 and GovHours = 0) then  --Per Adam 04.2022
			   gfhours
			   when HasStatusId = 2 and FunctionalityLevelId  = 33  and (MAF = 1 and MAF105 =0 ) and (gfhours > 105) then   --Per Adam 04.2022
			   105 -  GovHours
			   when HasStatusId = 2 and FunctionalityLevelId  = 33  and (MAF = 1 and MAF105 =0 ) and (gfhours >84 and gfhours <= 105 and GovHours <> 0) then   --Per Adam 04.2022
			 gfhours - GovHours
			   when HasStatusId = 2 and FunctionalityLevelId  = 33  and (MAF = 0 and MAF105 =1 ) and (gfhours >84 and gfhours <= 105 and GovHours = 0) then-- 222 --Per Adam 04.2022
			   gfhours - GovHours
			   when HasStatusId = 2 and FunctionalityLevelId  = 33  and (MAF = 1 and MAF105 =1 ) and (gfhours >84 and gfhours <= 105 and GovHours = 0) then  --Per Adam 04.2022
			   gfhours
			   when HasStatusId = 2 and FunctionalityLevelId  = 33  and (MAF = 1 and MAF105 =1 ) and (gfhours >84 and gfhours <= 105 and GovHours <> 0) then  --Per Adam 04.2022
			  gfhours - GovHours
			   --Per Adam 04.2022
			   --If Legacy Hours <84, use 84 minus Govt Hours
			   when HasStatusId = 2 and FunctionalityLevelId  = 33  and (MAF = 1 and MAF105 =0 ) and (gfhours <84) then  --Per Adam 04.2022
			   84 - iif(SubstractGovHours = 1,GovHours,0)
			   --gfhours - (select min([value]) from (select 84 as [value] union select gfhours) as maxt) - iif(SubstractGovHours = 1,GovHours,0)
			   when HasStatusId = 2 and FunctionalityLevelId  = 33  and (MAF = 1 and MAF105 =1 ) and (gfhours <84 and gfhours <> 0) then
			   84 - iif(SubstractGovHours = 1,GovHours,0)
			     --Per Adam 04.2022
			  --(select min([value]) from (select 84 as [value] union select gfhours) as maxt) - iif(SubstractGovHours = 1,GovHours,0)
			   when HasStatusId = 2 and FunctionalityLevelId  = 33  and (MAF = 1 and MAF105 =1 )  and gfhours = 0 then --666 --and coalesce(gfhours,0) = 0 then  --Per Adam 04.2022
			  (select 84 as [value]) - iif(SubstractGovHours = 1,GovHours,0)
			  when HasStatusId = 2 and FunctionalityLevelId  = 33  and (MAF = 0 and MAF105 =1 )  and gfhours = 0 then --666 --and coalesce(gfhours,0) = 0 then  --Per Adam 04.2022
			  (select 84 as [value]) - iif(SubstractGovHours = 1,GovHours,0)
			   when HasStatusId = 2 and FunctionalityLevelId  = 33  and (MAF = 0 and MAF105 =1 )  and gfhours = 84 then --666 --and coalesce(gfhours,0) = 0 then  --Per Adam 04.2022
			  (select 84 as [value]) - iif(SubstractGovHours = 1,GovHours,0)
			   when HasStatusId = 2 and FunctionalityLevelId  = 33  and (MAF = 1 and MAF105 =1 )  and gfhours = 84 then --666 --and coalesce(gfhours,0) = 0 then  --Per Adam 04.2022
			  (select 84 as [value]) - iif(SubstractGovHours = 1,GovHours,0)
			   when HasStatusId = 2 and FunctionalityLevelId  = 33  and (MAF = 1 and MAF105 = 0 )  and gfhours = 84 then  --and coalesce(gfhours,0) = 0 then  --Per Adam 04.2022
			  (select 84 as [value]) - iif(SubstractGovHours = 1,GovHours,0)
			  --Per Adam 04.2022
			  --For DAF Level 6 If Legacy Hours > 84, use legacy hours minus Govt Hours
			  when HasStatusId = 2 and FunctionalityLevelId  = 34 and (MAF = 1 and MAF105 =0 ) and gfhours >84 then
			  gfhours - GovHours
			  when HasStatusId = 2 and FunctionalityLevelId  = 34 and (MAF = 1 and MAF105 =1 ) and gfhours >84 then  
			  gfhours - GovHours
			  when HasStatusId = 2 and FunctionalityLevelId  = 34 and (MAF = 0 and MAF105 =1 ) and gfhours >84 then 
			 gfhours - GovHours
			   --Per Adam 04.2022
			  --If Legacy Hours <84, use 84 minus Govt Hours
			  when HasStatusId = 2 and FunctionalityLevelId  = 34 and (MAF = 1 and MAF105 =0 ) and gfhours <84 then
			   (select 84 as [value]) - iif(SubstractGovHours = 1,GovHours,0)
			 --(select min([value]) from (select 84 as [value] union select gfhours) as maxt) - iif(SubstractGovHours = 1,GovHours,0)
			  when HasStatusId = 2 and FunctionalityLevelId  = 34 and (MAF = 1 and MAF105 =1 ) and gfhours <84 then 
			   (select 84 as [value]) - iif(SubstractGovHours = 1,GovHours,0)
			  when HasStatusId = 2 and FunctionalityLevelId  = 34 and (MAF = 1 and MAF105 =1 ) and gfhours = 84 then 
			   (select 84 as [value]) - iif(SubstractGovHours = 1,GovHours,0)
			 when HasStatusId = 2 and FunctionalityLevelId  = 34 and (MAF = 1 and MAF105 =0 ) and gfhours = 84 then
			   (select 84 as [value]) - iif(SubstractGovHours = 1,GovHours,0)
             when HasStatusId = 2 and FunctionalityLevelId  = 34 and (MAF = 0 and MAF105 =1 ) and gfhours = 0 then
			   (select 84 as [value]) - iif(SubstractGovHours = 1,GovHours,0)

			 -- (select min([value]) from (select 84 as [value] union select gfhours) as maxt) - iif(SubstractGovHours = 1,GovHours,0)

			   --Per Adam 04.2022
			   --If there is a MAF and/or MAF 105+ For DAF Level 4 If Legacy Hours < 84, use 84 minus Govt Hours
			   when HasStatusId = 2 and  maf = 1 and maf105 = 1 and  FunctionalityLevelId  = 32 and gfhours < 84  then --555 --Per Adam 04.2022
			    (select 84  as [value] ) - iif(SubstractGovHours = 1,GovHours,0)
                   -- (select min([value]) from (select 84 as [value] union select gfhours) as maxt) - iif(SubstractGovHours = 1,GovHours,0)
			   --Per Adam 04.2022
			   --If there is a MAF and/or MAF 105+ For DAF Level 4 If Legacy Hours < 84, use 84 minus Govt Hours
			   when HasStatusId = 2 and  maf = 1 and maf105 = 0 and  FunctionalityLevelId  = 32 and gfhours < 84  then --Per Adam 04.2022
			    (select 84  as [value] ) - iif(SubstractGovHours = 1,GovHours,0)
                    --(select min([value]) from (select 84 as [value] union select gfhours) as maxt) - iif(SubstractGovHours = 1,GovHours,0)
			   -- when HasStatusId = 2  and (MAF = 0 and MAF105 =0 )
					--Per Adam 04.2022
					--For HAS 2 clients For DAF 4, 5 or 6 with no MAF and/or MAF 105+, the allowable hours are 40 minus government
			   when HasStatusId = 2  and (MAF = 0 and MAF105 =0 ) and FunctionalityLevelId in (32, 33, 34) then 
			    (select 40  as [value] ) - iif(SubstractGovHours = 1,GovHours,0)
			   --(select min([value]) from (select 40 as [value] union select FsHours) as maxt) - iif(SubstractGovHours = 1,GovHours,0)
			   --Per Adam 04.2022
				--For HAS 2 clients For DAF 4, 5 or 6 with no MAF and/or MAF 105+, the allowable hours are 40 minus government
			  
			   when HasStatusId = 2  and (MAF = 0 and MAF105 =1) and FunctionalityLevelId = 32 and gfhours <=84 then --555
			   (select 84  as [value] ) - iif(SubstractGovHours = 1,GovHours,0)
			   when HasStatusId = 2  and (MAF = 1 and MAF105 =0) and FunctionalityLevelId = 32 and gfhours <=84 then --555
			   (select 84  as [value] ) - iif(SubstractGovHours = 1,GovHours,0)
			    when HasStatusId = 2  and (MAF = 1 and MAF105 =0) and FunctionalityLevelId = 32 and gfhours >84 then --555 - February 2023
			   gfhours - GovHours
			    when HasStatusId = 2  and (MAF = 0 and MAF105 =1) and FunctionalityLevelId = 33 and (gfhours >84 and gfhours<=105) then --555
			   (select gfhours  as [value] ) - iif(SubstractGovHours = 1,GovHours,0)
			    when HasStatusId = 2  and (MAF = 0 and MAF105 =1) and FunctionalityLevelId = 33 and (gfhours <= 84) then --555
			   (select 84 as [value] ) - iif(SubstractGovHours = 1,GovHours,0)
			     when HasStatusId = 2  and (MAF = 1 and MAF105 =1) and FunctionalityLevelId = 33 and (gfhours > 105 and gfhours<=168) then --555
			   (select gfhours  as [value] ) - iif(SubstractGovHours = 1,GovHours,0)
			   --Lena 04.2024_ITHD-58926
			   when HasStatusId = 2  and (MAF = 0 and MAF105 =1) and FunctionalityLevelId = 33 and (gfhours > 105 and gfhours<=168) then --555
			   (select gfhours  as [value] ) - iif(SubstractGovHours = 1,GovHours,0)
			    when HasStatusId = 2  and (MAF = 0 and MAF105 =1) and FunctionalityLevelId = 34 and gfhours <= 84 then --555
			   (select 84  as [value] ) - iif(SubstractGovHours = 1,GovHours,0)
			     when HasStatusId = 2  and (MAF = 0 and MAF105 =1) and FunctionalityLevelId = 34 and gfhours > 84 then --555
			   (select gfhours  as [value] ) - iif(SubstractGovHours = 1,GovHours,0)

			   

				--For 2024:
			   --HAS4
			   --Lena Kunisky changed
				 when HasStatusId = 4 and FunctionalityLevelId = 25 then 4 - iif(SubstractGovHours = 1,GovHours,0)
				-- (select min([value]) from (select 4 as [value] union select gfhours) as maxt) - iif(SubstractGovHours = 1,GovHours,0) 
              
                when HasStatusId = 4 and FunctionalityLevelId = 26 then 10 - iif(SubstractGovHours = 1,GovHours,0)
                -- (select min([value]) from (select 10 as [value] union select gfhours) as maxt) - iif(SubstractGovHours = 1,GovHours,0) 

                 when HasStatusId = 4 and FunctionalityLevelId in (27, 32, 33, 34)  then 25 - iif(SubstractGovHours = 1,GovHours,0) 
                    --(select min([value]) from (select 25 as [value] union select gfhours) as maxt) - iif(SubstractGovHours = 1,GovHours,0) 

                else 0
            end as HcCap,
            ----Mike code
            ----FSHours - (select max([value]) from (select HasHours as [value] union select GovHours) as maxt) as HospiceCareCap
                    ----accorging to Ali this is the calculation:
                    ----IF HAS= 2 IF MAF = NULL and MAF105 = NULL  then Hospice = 0
                    ----IF MAF = Yes and MAF105 = No then (select min([value]) from (select 105 as [value] union select FSHours) as mint) – (select(max([value]) from (GFhours,HasHours) – GovHours 
                    ----IF MAF105 = YES then FSHours - (select(max([value]) from (GFhours,HasHours) – GovHours
                    case when HasStatusId = 2 and maf105 = 1 and FunctionalityLevelId not in  (32, 33, 34) then  FSHours - (select max([value1]) from (select 84 as [value1] union select gfhours) as maxt)  - GovHours --LenaK 105; LenaK 84
                           when HasStatusId = 2 and maf = 1 and maf105 = 0 then 
                                       (select min([value]) from (select 84 as [value] union select FSHours) as mint) - (select max([value1]) from (select 84 as [value1] union select gfhours) as maxt)  - GovHours
                           else 0 
                     end as HospiceCareCap,
                     --Temporary/Transitional Care Services 2025 Diamond-269
   case when HasStatusId = 1 and FunctionalityLevelId  = 25 then 4 --555
     
	 when HasStatusId = 1 and FunctionalityLevelId  = 26 then 10

	 when HasStatusId = 1 and FunctionalityLevelId  = 27 then 25

	 when HasStatusId = 1 and FunctionalityLevelId  in (32, 33, 34) and maf = 0 and maf105 = 0 then 40

	 when HasStatusId = 1 and FunctionalityLevelId in (32, 33, 34) and maf = 1 and maf105 = 1 then 56

	 when HasStatusId = 1 and FunctionalityLevelId  in (32, 33, 34) and maf = 0 and maf105 = 1 then 56

	 when HasStatusId = 1 and FunctionalityLevelId  in (32, 33, 34) and maf = 1 and maf105 = 0 then 56

	 when HasStatusId = 2 and FunctionalityLevelId  = 25 then 4

	 when HasStatusId = 2 and FunctionalityLevelId  = 26 then 10

	 when HasStatusId = 2 and FunctionalityLevelId  = 27 then 25

	 when HasStatusId = 2 and FunctionalityLevelId  in (32, 33, 34) and maf = 0 and maf105 = 0 then 40

	 when HasStatusId = 2 and FunctionalityLevelId in (32, 33, 34) and maf = 1 and maf105 = 1 then 56

	 when HasStatusId = 2 and FunctionalityLevelId  in (32, 33, 34) and maf = 0 and maf105 = 1 then 56

	 when HasStatusId = 2 and FunctionalityLevelId  in (32, 33, 34) and maf = 1 and maf105 = 0 then 56
	  
	 when HasStatusId = 3 and FunctionalityLevelId  = 25  then 4

	 when HasStatusId = 3 and FunctionalityLevelId  = 26 then 10

	 when HasStatusId = 3 and FunctionalityLevelId  = 27 then 25

	  when HasStatusId = 3 and FunctionalityLevelId  in (32, 33, 34) and maf = 0 and maf105 = 0 then 40

	 when HasStatusId = 3 and FunctionalityLevelId in (32, 33, 34) and maf = 1 and maf105 = 1 then 56

	 when HasStatusId = 3 and FunctionalityLevelId  in (32, 33, 34) and maf = 0 and maf105 = 1 then 56

	 when HasStatusId = 3 and FunctionalityLevelId  in (32, 33, 34) and maf = 1 and maf105 = 0 then 56

	 else 0 

    
     end as TemporaryTransitionalCareCap

        from mafs as t
    )
	--select * 
       select t.ClientId,  
             t.AgencyGroupId,
             cast(t.StartDate as date) as StartDate,
             cast(t.EndDate as date) as EndDate,
             t.JoinDate,
             t.LeaveDate,
             t.DeceasedDate,
			 iif(t.HcCap<=0,0,t.HcCap) as HcCap,
			 --55 as HcCap,
             iif(HospiceCareCap < 0, 0,HospiceCareCap) as HospiceCareCap,
			-- iif(HospiceCareCap < 0, 55,HospiceCareCap) as HospiceCareCap,
			 --55.00 as HospiceCareCap, 
             iif(t.GovHours < 0, 0,t.GovHours) as GovHcHours,
			 t.HasStatusId,
			 t.FunctionalityLevelId,
			 t.gfhours,
			 t.Has2,
			 t.Maf,
			 t.Maf105,
			 t.gfstartdate,
			 t.gfenddate,
             iif(t.TemporaryTransitionalCareCap <= 0, 0,t.TemporaryTransitionalCareCap) as TemporaryTransitionalCareCap
			-- t.FSHours
			-- t.HAS2Date
			
			 
			 
            -- t.HcCap as HCCAp1
             --case when HospiceCareCap < 0 then 0 else HospiceCareCap end as HospiceCareCap,
             --case when t.GovHours < 0 then 0 else t.GovHours end as GovHcHours--,
             --t.FSHours,t.HasHours,t.maf105,t.maf, t.gfhours,FunctionalityLevelId,HasStatusId
       from hccaps as t
	   --where ClientId = 291110















GO


