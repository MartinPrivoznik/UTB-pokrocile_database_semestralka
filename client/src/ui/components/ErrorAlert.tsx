import { Alert, Text } from '@mantine/core'

export function ErrorAlert({ errors }: { errors: string[] }) {
  if (errors.length === 0) return null

  return (
    <Alert color="red" title="Error">
      {errors.map((message) => (
        <Text key={message} size="sm">
          {message}
        </Text>
      ))}
    </Alert>
  )
}
