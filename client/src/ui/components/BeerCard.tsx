import { Card, Stack, Text } from '@mantine/core'
import { Link } from 'react-router'
import type { Beer } from '../../domain/beer.ts'
import { BeerBadges } from './BeerBadges.tsx'

export function BeerCard({ beer, breweryName }: { beer: Beer; breweryName?: string }) {
  return (
    <Card component={Link} to={`/beers/${beer.beer_id}`} withBorder shadow="xs">
      <Stack justify="space-between" h="100%">
        <div>
          <Text fw={600}>{beer.name}</Text>
          <Text size="sm" c="dimmed">
            {breweryName}
          </Text>
        </div>
        <BeerBadges beer={beer} />
      </Stack>
    </Card>
  )
}
