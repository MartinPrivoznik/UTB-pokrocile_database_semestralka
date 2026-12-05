import { useCallback } from 'react'
import { getBeer } from '../api/beerApi.ts'
import { getBrewery } from '../api/breweryApi.ts'
import { useLoad } from './useLoad.ts'

// One beer and its brewery: two requests, linked by brewery_id.
export function useBeer(id: string) {
  const load = useCallback(async () => {
    const beer = await getBeer(id)
    const brewery = await getBrewery(beer.brewery_id)
    return { beer, brewery }
  }, [id])

  return useLoad(load)
}
