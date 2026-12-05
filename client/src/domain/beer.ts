// A beer as the API returns it.
export interface Beer {
  beer_id: string
  name: string
  style: string
  abv: number
  brewery_id: string
  description: string
}

// The fields a user fills in. A field that is left out is not sent to the API.
export type BeerInput = Partial<Omit<Beer, 'beer_id'>>
