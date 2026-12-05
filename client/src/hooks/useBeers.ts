import { useCallback, useState } from 'react'
import { getBeers, searchBeers } from '../api/beerApi.ts'
import { getBreweries } from '../api/breweryApi.ts'
import { useLoad } from './useLoad.ts'

// The list on the Home page: all beers, or the result of a search.
export function useBeers() {
  // An object, so that searching for the same text again sends a new request.
  const [search, setSearch] = useState({ query: '' })

  const load = useCallback(async () => {
    const query = search.query.trim()
    const [beers, breweries] = await Promise.all([
      query ? searchBeers(query) : getBeers(),
      getBreweries(),
    ])
    return { beers, breweries }
  }, [search])

  return { ...useLoad(load), search: (query: string) => setSearch({ query }) }
}
