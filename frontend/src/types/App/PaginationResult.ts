export default interface PaginationResult<T>{
    data:T[]
    pageNumber:number
    pageSize:number
    firstPage:string|null
    lastPage:string
    totalPages:number
    totalRecords:number
    nextPage:string
    previousPage:string|null
}