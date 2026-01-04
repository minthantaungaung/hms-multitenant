namespace Bim.Synapta.Ehr.Contracts.Constants.Enums
{
    public enum TenantStatus
    {
        Pending = 0,
        Provisioning = 1,
        Active = 2,
        Failed = 3
    }
    public enum GenderEnum
    {
        Male=1,
        Female=2
    }

    public enum AddressUseEnum
    {
        CURRENT=1,
        PAST=2,
        TEMPORARY=3
    }

    public enum AddressTypeEnum
    {
        HOME=1,
        WORK=2
    }
    public enum ContactTypeEnum
    {
        HOME=1,
        WORK=2
    }
    public enum MaritalStatusEnum
    {
        SINGLE = 0,
        MARRIED = 1,
        WIDOWED = 2,
        DIVOCED = 3,
        LEGALLY_SEPARATED = 4,
        UNMARRIED=5,
        INTERLOCUTRY=6,
        POLYGAMOUS=7,
        DOMESTIC_PARTNER=8,
        ANNULLEd=9,
        UNKNOWN=10
    }

    public enum CardTypeEnum
    {
        NRC=1,
        PASSPORT=2,
        DRIVER_LICENSE=3,
        STUDENT_CARD=4,
        EMPLOYEE_CARD=5

    }

    public enum ResidencyCodeEnum
    {
        CITIZEN=1,
        ASSOCIATE_CITIZEN=2,
        NATURALIZED_CITIZEN=3,
        NATIONAL_VERIFICATION=4,
        MONK=5,
        NUN=6
    }

    public enum VisitTypeEnu
    {
        OP=1,
        ID=2,
        Pp=3
    }

    public enum VisitSubTypeEnum {
        TELE_CONSULT=1,
        HOME_VISIT=3,
    }

    public enum TriAgeLevelEnum
    {
        TRIAGE_1=1,
        TRIAGE_2 = 2,
        TRIAGE_3 = 3,
        TRIAGE_4 = 4,
        TRIAGE_5 = 5
    }

    public enum APVUEnum
    {
        ALERT=1,
        VERBAL=2,
        PAIN=3,
        UNCONCIUS=4
    }

    public enum  VitalBaseScoreTypeEnum
    {
        EWS=1,
        MEOWS=2,
        PEWS=3
    }

    public enum VitalSignInputTypeEnum
    {
        NUMBER = 1,
        DROPDOW = 2,
        BOOLEAN = 3
    }

    public enum SeverityLevelEnum
    {
        MILD = 1,
        MODERATE = 2,
        SEVERE = 3
    }

    public enum SeverityLevel4Enum
    {
        NONE=0,
        MILD = 1,
        MODERATE = 2,
        SEVERE = 3
    }
    public enum SeverityLevel5Enum
    {
        NONE = 0,
        VERY_MILD=1,
        MILD = 2,
        MODERATE = 3,
        SEVERE = 4
    }

    public enum OnSetTypeEnum
    {
        DATE=1,
        PERIOD=2,
        AGE=3,
        STRING=4
    }

    public enum OnSetNatureEnum
    {
        SUDDEN=1,
        INSIDIOUS=2,
        GRADUAL=3,
        ACUTE=4,
        RAPID=5,
        ABRUPT=6,
        CHRONIC=7,
        INTERMITTENT=8,
        RECURRENT=9
    }

    public enum ClinicalNoteTypeEnum
    {
        HISTory=1,
        EXAMINATION=2,
        MEDICATION_HISTRYY=3,
        TREATMENT=4,
        SCCREENING_TEST=5,
        PLAN_OF_CARE=6,
        REVIEW_OF_SYSTEM=7,
        STATUS_UPDATE=8,
        RESPONSE_TO_TREATMENT=9,
        HEALTH_EDUCATION=10,
        PLAIN_DOCUMENT=11
    }

    public enum ClinicalNoteCategoryEnum
    {
        INTAKE_NOTE=1,
        PROGRESS_NOTE=2
    }

    public enum TemplateTypeEnum
    {
        PATIENT_WISE=1,
        VISTI_WISE=2,
        SESSION_WISE=3
    }

    public enum TemplateFieldTypeEnum
    {
        CHECK_BOX=1,
        RADIO_BUTTON=2,
        BOOLEAN=3,
        NUMBER_INPUT=4,
        TEXT_INUPT=5,
        TEXT_AREA=6,
        DATE_PICKER=7,
        DATE_TIME_PICKER=8,
        TIME_PICKER=9,
        DROPDOWN=10,
        SWITCH=11,
        SLIDER=12,
        FILE_UPLOAD=13,
        HTML_TEXT=14
    }

    public enum DiagnosisTypeEnum
    {
        ADMISSION=1,
        PROVISIONAL=2,
        PRINCIPAL=3,
        CONFIRMED=4,
        DISCHARGE_IPD_ED=5,
        SECONDARY = 6,
        DISCHARGE = 7,
        DIFFERENTIAL=8
    }

    public enum SecondaryDiagnosisTypeEnum
    {
        COMORBIDITY=1,
        COMPLICATION=2,
        HOSPITAL_ACQUIRED=3
    }

    public enum ICD11CodeTypeEnum
    {
        STEM_CODE=1,
        SUPPLEMENTARY_CODE=2,
        EXTENSION_CODE=3
    }

    public enum ICD10CodeLevelEnum
    {
        CHAPTER=1,
        BLOCK=2,
        CATEGORY=3,
        SUBCATEGORY=4,
        EXTENSION=5
    }

    public enum ICDVersionEnum
    {
        ICD_10=1,
        ICD_11=2,
    }

    public enum PrescriptionTypeEnum
    {
        ROUTINE=1,
        DISCHAGRE=2
    }

    public enum MedicationOrderTypeEnum
    {
        PRN=1,
        STAT=2,
        STAT_PRN=3
    }

    public enum MedicationRouteGroupEnum
    {
        ENTERAL = 1,
        PARENTERAL = 2,
        TOPICAL = 3
    }

    public enum PrescriptionItemRoleEnum
    {
        MAIN=1,
        PRECEDENCE=2,
        FOLLOWER=3,
        ADDITION=4
    }

    public enum FoodRelationEnum {
        BEFORE_MEAL=1,
        WITH_MEAL=2,
        AFTER_MEAL=3,
        BEFORE_BREAKFAST=4,
        WITH_BREAKFAST=5,
        AFTER_BREAKFAST=6,
        BEFORE_LUNCH=7,
        WITH_LUNCH=8,
        AFTER_LUNCH=9,
        BEFORE_DINNER=10,
        WITH_DINNER=11,
        AFTER_DINNER=12
    }

    public enum ReferralPriorityEnum
    {
        ROUTINE=1,
        URGENT=2,
        EMERGENCY=3,
        ELECTIVE=4,
        FOLLOW_UP=5
    }
    public enum ReferTypeEnum
    {
        Pending=1,
        Received=2,
        InProgress=3,
        Completed=4,
        Canceled=5,
        Declined=6,
        OnHold=7
    }
    public enum UnitTypeEnum
    {
        LENGTH=1,
        WEIGHT=2,
        TEMPERATURE=3,
        VOLUME=4,
        TIME=5,
        PRESSURE=6,
        SPEED=7,
        CONCENTRATION=8,
        ENERGY=9,
        SUBSTANCE=10,
        FLOW_RATE=11,
        AREA=12,
        VISCOSITY=13,
        ELECTRAL=14,
        RADIOACTIVITY=15,
        LIGHT=16,
        SOUND=17,
        PH=18,
        OSMOLARITY=19,
        DOSE=20
    }

    public enum StatusTypeTypeEnum
    {
        INVESTIGATION_ORDER_STATUS=1,
        VISIT_STATUS=2,
        APPOINTMENT_STATU=3,
        PRESCRIPTION_STATUS=4,
        MEDICATION_STATUS=5,
        DISCHARGE_SUMMARY_STATUS=6,
        REFERRAL_STATUS=7,
        BED_STATUS=8,
        OPD_ROOM_STATUS=9,
        OT_ROOM_STATUS=10
    }

    public enum LogLevelEnum {
        TRACE = 1,
        DEBUG=2,
        INFO=3,
        WARN=4,
        ERROR=5,
        FATAL=6
    }

    public enum OpIpEdEnum
    {

    }
    public enum OnsetDateTypeEnum
    {

    }
    public enum OnsetTypeEnum
    {
        DATE_TIME = 1,
        PERIOD = 2,
        AGE = 3,
        STRING = 4
    }
    public enum AgeUnitEnum
    {
        MINUTE = 1,
        HOUR = 2,
        DAY = 3,
        MONTH = 4,
        YEAR = 5
    }
    public enum VerbEnum
    {

    }
}

