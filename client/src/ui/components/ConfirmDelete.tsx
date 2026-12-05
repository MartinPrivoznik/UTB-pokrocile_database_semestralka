import { Button, Group, Modal, Stack, Text } from '@mantine/core'

interface Props {
  opened: boolean
  name: string
  onConfirm: () => void
  onCancel: () => void
}

export function ConfirmDelete({ opened, name, onConfirm, onCancel }: Props) {
  return (
    <Modal opened={opened} onClose={onCancel} title="Delete beer" centered>
      <Stack>
        <Text>Do you really want to delete {name}?</Text>
        <Group justify="flex-end">
          <Button variant="default" onClick={onCancel}>
            Cancel
          </Button>
          <Button color="red" onClick={onConfirm}>
            Delete
          </Button>
        </Group>
      </Stack>
    </Modal>
  )
}
