import { Button, Group, Loader, Stack, Title } from '@mantine/core'
import { useDisclosure } from '@mantine/hooks'
import { useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import type { BeerInput } from '../../domain/beer.ts'
import { useBeer } from '../../hooks/useBeer.ts'
import { useBeerActions } from '../../hooks/useBeerActions.ts'
import { BeerDetails } from '../components/BeerDetails.tsx'
import { BeerForm } from '../components/BeerForm.tsx'
import { ConfirmDelete } from '../components/ConfirmDelete.tsx'
import { ErrorAlert } from '../components/ErrorAlert.tsx'

// Details of one beer, with the edit mode and deleting.
export function BeerPage() {
  const { id = '' } = useParams()
  const { data, errors, loading } = useBeer(id)
  const actions = useBeerActions()
  const navigate = useNavigate()
  const [editing, setEditing] = useState(false)
  const [confirming, confirm] = useDisclosure(false)

  const back = (
    <Button component={Link} to="/" variant="subtle">
      Back
    </Button>
  )

  if (loading) return <Loader />

  if (!data) {
    return (
      <Stack align="flex-start">
        <ErrorAlert errors={errors} />
        {back}
      </Stack>
    )
  }

  // After a successful change the app returns to Home, which loads fresh data.
  async function save(changes: BeerInput) {
    if (await actions.update(id, changes)) navigate('/')
  }

  async function remove() {
    confirm.close()
    if (await actions.remove(id)) navigate('/')
  }

  function cancelEditing() {
    actions.clearErrors()
    setEditing(false)
  }

  if (editing) {
    return (
      <Stack>
        <Title order={2}>Edit beer</Title>
        <ErrorAlert errors={actions.errors} />
        <BeerForm beer={data.beer} busy={actions.busy} onSubmit={save} onCancel={cancelEditing} />
      </Stack>
    )
  }

  return (
    <Stack>
      <ErrorAlert errors={actions.errors} />
      <BeerDetails beer={data.beer} brewery={data.brewery} />
      <Group justify="space-between">
        {back}
        <Group>
          <Button variant="default" onClick={() => setEditing(true)}>
            Edit
          </Button>
          <Button color="red" loading={actions.busy} onClick={confirm.open}>
            Delete
          </Button>
        </Group>
      </Group>
      <ConfirmDelete opened={confirming} name={data.beer.name} onConfirm={remove} onCancel={confirm.close} />
    </Stack>
  )
}
