export default interface CreateCookingGroupDto{
    name:string,
    description: string,
    dioezesanverbandIds: number[],
    includeProjektTeamAndHelpers:boolean
}