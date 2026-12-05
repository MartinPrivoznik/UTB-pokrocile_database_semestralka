import { Button, Group, Loader, SimpleGrid, Stack, Text, TextInput } from '@mantine/core'
import { useState, type SubmitEvent } from 'react'
import { Link } from 'react-router'
import { useBeers } from '../../hooks/useBeers.ts'
import { BeerCard } from '../components/BeerCard.tsx'
import { ErrorAlert } from '../components/ErrorAlert.tsx'

export function HomePage() {
  const { data, errors, loading, search } = useBeers()
  const [query, setQuery] = useState('')

  function submit(event: SubmitEvent) {
    event.preventDefault()
    search(query)
  }

  return (
    <Stack>
      <Group>
        <form onSubmit={submit} style={{ flex: 1 }}>
          <Group wrap="nowrap">
            <TextInput
              flex={1}
              aria-label="Search beers"
              placeholder="Search beers"
              value={query}
              onChange={(event) => setQuery(event.currentTarget.value)}
            />
            <Button type="submit" variant="default">
              Search
            </Button>
          </Group>
        </form>
        <Button component={Link} to="/beers/new">
          New beer
        </Button>
      </Group>

      <ErrorAlert errors={errors} />
      {loading && <Loader />}
      {!loading && data?.beers.length === 0 && <Text c="dimmed">No beers found.</Text>}

      {!loading && (
        <SimpleGrid cols={{ base: 1, xs: 2, md: 3 }}>
          {data?.beers.map((beer) => (
            <BeerCard
              key={beer.beer_id}
              beer={beer}
              breweryName={data.breweries.find((brewery) => brewery.brewery_id === beer.brewery_id)?.name}
            />
          ))}
        </SimpleGrid>
      )}
    </Stack>
  )
}
