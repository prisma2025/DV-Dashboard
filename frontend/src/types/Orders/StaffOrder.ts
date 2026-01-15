import Order from "./Order";

export default interface StaffOrder extends Order{
    workingGroup:string | null;
    assignedTask:string | null;
    assignedTaskOther:boolean | null;
    medicalSkills:boolean | null;
    canDriveLoader:boolean | null;
    canDriveForklift:boolean | null;
    canLeadGroups:boolean | null;
    skillsOther:boolean | null;
}