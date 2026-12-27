src/
├── types/portal.ts               # All interfaces (Property, AssessmentYear, DetailRow, DocumentItem, etc.)
├── data/mockPortalData.ts        # Realistic mock fixture matching types/portal.ts
├── components/
│   ├── layout/
│   │   ├── TopBar.vue
│   │   ├── SidebarNav.vue
│   │   └── AppFooter.vue
│   └── overview/
│       ├── PropertyInfoCard.vue
│       ├── AssessmentHistoryCard.vue
│       ├── TaxpayerCard.vue
│       ├── SpecialIndicatorsCard.vue
│       ├── AssessmentDetailsTable.vue
│       ├── GenerateDocumentsCard.vue
│       └── UploadedDocumentsCard.vue
└── views/PropertyOverviewView.vue
