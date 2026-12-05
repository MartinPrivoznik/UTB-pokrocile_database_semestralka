import { useState } from 'react'
import { createBeer, deleteBeer, updateBeer } from '../api/beerApi.ts'
import type { BeerInput } from '../domain/beer.ts'
import { errorMessages } from './errorMessages.ts'

// Adding, editing and deleting. Each action returns true when the API accepted it.
export function useBeerActions() {
  const [errors, setErrors] = useState<string[]>([])
  const [busy, setBusy] = useState(false)

  async function run(action: () => Promise<unknown>) {
    setBusy(true)
    setErrors([])
    try {
      await action()
      return true
    } catch (error) {
      setErrors(errorMessages(error))
      return false
    } finally {
      setBusy(false)
    }
  }

  return {
    errors,
    busy,
    clearErrors: () => setErrors([]),
    // The client generates the id of a new beer.
    create: (beer: BeerInput) => run(() => createBeer({ ...beer, beer_id: crypto.randomUUID() })),
    update: (id: string, changes: BeerInput) => run(() => updateBeer(id, changes)),
    remove: (id: string) => run(() => deleteBeer(id)),
  }
}
