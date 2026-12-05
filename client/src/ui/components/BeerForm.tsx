import { Button, Group, NumberInput, Select, Stack, Textarea, TextInput } from '@mantine/core'
import { useForm } from '@mantine/form'
import type { Beer, BeerInput } from '../../domain/beer.ts'
import { useBreweries } from '../../hooks/useBreweries.ts'
import { ErrorAlert } from './ErrorAlert.tsx'

interface Props {
  beer?: Beer // The edited beer; missing for a new one.
  busy: boolean
  onSubmit: (input: BeerInput) => void
  onCancel: () => void
}

// The same form adds and edits a beer. The values are validated by the API.
export function BeerForm({ beer, busy, onSubmit, onCancel }: Props) {
  const breweries = useBreweries()
  const form = useForm({
    initialValues: {
      name: beer?.name ?? '',
      style: beer?.style ?? '',
      abv: (beer?.abv ?? '') as number | string,
      brewery_id: beer?.brewery_id ?? null,
      description: beer?.description ?? '',
    },
  })

  // An empty number or brewery is left out, so that the API reports it as missing.
  const submit = form.onSubmit((values) =>
    onSubmit({
      ...values,
      abv: values.abv === '' ? undefined : Number(values.abv),
      brewery_id: values.brewery_id ?? undefined,
    }),
  )

  return (
    <form onSubmit={submit}>
      <Stack>
        <ErrorAlert errors={breweries.errors} />
        <TextInput label="Name" withAsterisk {...form.getInputProps('name')} />
        <TextInput label="Style" {...form.getInputProps('style')} />
        <NumberInput
          label="ABV (%)"
          withAsterisk
          // When editing, a field that is not sent keeps its old value, so it must not be left empty.
          required={beer !== undefined}
          step={0.1}
          {...form.getInputProps('abv')}
        />
        <Select
          label="Brewery"
          withAsterisk
          allowDeselect={false}
          data={breweries.data?.map((brewery) => ({ value: brewery.brewery_id, label: brewery.name }))}
          {...form.getInputProps('brewery_id')}
        />
        <Textarea label="Description" autosize minRows={3} {...form.getInputProps('description')} />
        <Group justify="flex-end">
          <Button variant="default" onClick={onCancel}>
            Cancel
          </Button>
          <Button type="submit" loading={busy}>
            Save
          </Button>
        </Group>
      </Stack>
    </form>
  )
}
