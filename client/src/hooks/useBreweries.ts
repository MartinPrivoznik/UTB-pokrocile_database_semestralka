import { getBreweries } from '../api/breweryApi.ts'
import { useLoad } from './useLoad.ts'

export function useBreweries() {
  return useLoad(getBreweries)
}
