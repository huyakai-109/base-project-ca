import { clsx, type ClassValue } from 'clsx'

/** Joins conditional class names: cn('btn', isActive && 'btn-active'). */
export function cn(...values: ClassValue[]): string {
  return clsx(values)
}
