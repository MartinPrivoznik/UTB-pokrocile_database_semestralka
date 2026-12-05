import { Button, Group, Loader, SimpleGrid, Stack, Text, TextInput } from '@mantine/core'
import { useDebouncedValue } from '@mantine/hooks'
import { useState } from 'react'
import { Link } from 'react-router'
import { useBeers } from '../../hooks/useBeers.ts'
import { BeerCard } from '../components/BeerCard.tsx'
import { ErrorAlert } from '../components/ErrorAlert.tsx'

export function HomePage() {
  const [text, setText] = useState('')
  // The search starts by itself, 300 ms after the last key press.
  const [query] = useDebouncedValue(text.trim(), 300)
  const { beers, breweries, errors, loading } = useBeers(query)

  return (
    <Stack>
      <Group>
        <TextInput
          flex={1}
          aria-label="Search beers"
          placeholder="Search beers"
          value={text}
          onChange={(event) => setText(event.currentTarget.value)}
          rightSection={loading && <Loader size="xs" />}
        />
        <Button component={Link} to="/beers/new">
          New beer
        </Button>
      </Group>

      <ErrorAlert errors={errors} />
      {beers?.length === 0 && <Text c="dimmed">No beers found.</Text>}

      {/* The previous beers stay on screen while the next search is running. */}
      {beers && breweries && (
        <SimpleGrid cols={{ base: 1, xs: 2, md: 3 }}>
          {beers.map((beer) => (
            <BeerCard
              key={beer.beer_id}
              beer={beer}
              breweryName={breweries.find((brewery) => brewery.brewery_id === beer.brewery_id)?.name}
            />
          ))}
        </SimpleGrid>
      )}
    </Stack>
  )
}
