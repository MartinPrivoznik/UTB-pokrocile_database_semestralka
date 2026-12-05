import { Anchor, Container, Stack, Title } from '@mantine/core'
import { Link, Navigate, Route, Routes } from 'react-router'
import { BeerPage } from './ui/pages/BeerPage.tsx'
import { HomePage } from './ui/pages/HomePage.tsx'
import { NewBeerPage } from './ui/pages/NewBeerPage.tsx'

export function App() {
  return (
    <Container size="md" py="xl">
      <Stack gap="lg">
        <Anchor component={Link} to="/" underline="never" c="dark">
          <Title order={1}>🍺 Beer Catalog</Title>
        </Anchor>
        <Routes>
          <Route path="/" element={<HomePage />} />
          <Route path="/beers/new" element={<NewBeerPage />} />
          <Route path="/beers/:id" element={<BeerPage />} />
          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </Stack>
    </Container>
  )
}
