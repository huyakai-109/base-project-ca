/**
 * The API response envelope (BE/WebApi/Models/Responses/Base, camelCase JSON).
 * Field names are a contract with the API: change them only together with it.
 */

export interface ValidateRes {
  key: string
  errors: string[]
}

/** `ExecutionRes`: the base every response extends. */
export interface ExecutionRes {
  success: boolean
  errorCode?: string | null
  error?: string | null
  validates?: ValidateRes[] | null
}

/** `ResultRes<T>` */
export interface ResultRes<T> extends ExecutionRes {
  result?: T | null
}

/** `PaginationRes` */
export interface PaginationRes {
  pageNumber: number
  pageSize: number
  totalPages: number
  totalItems: number
  currentCount: number
}

/** `PaginationResultRes<T>` */
export interface PaginationResultRes<T> extends ResultRes<T> {
  pagination?: PaginationRes | null
}

/** `SearchReq`: query-string paging shared by every list endpoint. */
export interface SearchParams {
  /** Page number, from 1. */
  start?: number
  /** Page size. */
  length?: number
  keyword?: string
  column?: string
  direction?: 'asc' | 'desc'
}
