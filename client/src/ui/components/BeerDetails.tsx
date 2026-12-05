import { Card, Divider, Stack, Text, Title } from '@mantine/core'
import type { Beer } from '../../domain/beer.ts'
import type { Brewery } from '../../domain/brewery.ts'
import { BeerBadges } from './BeerBadges.tsx'

export function BeerDetails({ beer, brewery }: { beer: Beer; brewery: Brewery }) {
  return (
    <Card withBorder shadow="xs" padding="lg">
      <Stack>
        <Title order={2}>{beer.name}</Title>
        <BeerBadges beer={beer} />
        <Text>{beer.description}</Text>
        <Divider label="Brewery" labelPosition="left" />
        <div>
          <Text fw={600}>{brewery.name}</Text>
          <Text size="sm" c="dimmed">
            {brewery.city}, founded {brewery.founded_year}
          </Text>
        </div>
      </Stack>
    </Card>
  )
}
