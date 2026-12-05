import { Stack, Title } from '@mantine/core'
import { useNavigate } from 'react-router'
import type { BeerInput } from '../../domain/beer.ts'
import { useBeerActions } from '../../hooks/useBeerActions.ts'
import { BeerForm } from '../components/BeerForm.tsx'
import { ErrorAlert } from '../components/ErrorAlert.tsx'

export function NewBeerPage() {
  const actions = useBeerActions()
  const navigate = useNavigate()

  async function save(input: BeerInput) {
    if (await actions.create(input)) navigate('/')
  }

  return (
    <Stack>
      <Title order={2}>New beer</Title>
      <ErrorAlert errors={actions.errors} />
      <BeerForm busy={actions.busy} onSubmit={save} onCancel={() => navigate('/')} />
    </Stack>
  )
}
