import { Badge, Group, Text } from '@mantine/core'
import type { Beer } from '../../domain/beer.ts'

// Style and alcohol content, shown on the card and in the details.
export function BeerBadges({ beer }: { beer: Beer }) {
  return (
    <Group justify="space-between">
      <Badge variant="light">{beer.style || 'Unknown style'}</Badge>
      <Text fw={600}>{beer.abv} %</Text>
    </Group>
  )
}
