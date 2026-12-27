import type {
  AssessmentYear,
  DetailRow,
  DocumentItem,
  DocumentType,
  GenerateDocumentItem,
  PortalUser,
  Property,
  PropertySpecs,
  SidebarNavGroup,
  SpecialIndicators,
  SubNavTab,
  Taxpayer,
} from '../types/portal';

export const mockProperty: Property = {
  id: 'PARCEL-0042',
  name: 'Cedar Hollow Residence',
  imageUrl: '/assets/parcel-image-placeholder.svg',
  address: '4821 Cedar Hollow Lane',
  township: 'Ridgeview Township',
  propertyClass: 'Residential',
  taxCode: 'T-100',
  buildingSqFt: 2450,
  landSqFt: 12000,
};

export const mockPropertySpecs: PropertySpecs = {
  resType: 'Single Family',
  buildingUse: 'Residential',
  aptDesc: '3 Bedroom / 2.5 Bath',
  baths: 2.5,
  basement: 'Full (Unfinished)',
  attic: 'Yes',
  acType: 'Central',
  fireplace: '2',
  garage: '2-Car Attached',
};

export const mockAssessmentYears: AssessmentYear[] = [
  { year: 2026, passType: '2nd Pass', land: 85_000, imp: 240_000, total: 325_000 },
  { year: 2025, passType: 'Final', land: 78_000, imp: 230_000, total: 308_000 },
  { year: 2024, passType: 'Final', land: 72_000, imp: 220_000, total: 292_000 },
];

export const mockDetailRows: DetailRow[] = [
  {
    rowType: 'Land',
    recNumber: 'LR-001',
    unitClass: 'Residential Land',
    condUnit: 'Good',
    frontFtPricing: 120,
    unitPrice: 18,
    reproCost: 216_000,
    age: 0,
    ecoLvl: 'Standard',
    pctAssess: 100,
    relParcel: 'PARCEL-0042',
    totValue: 216_000,
    assmtVal: 216_000,
    marketVal: 325_000,
  },
  {
    rowType: 'Improvement',
    recNumber: 'IM-001',
    unitClass: 'Residential Improvement',
    condUnit: 'Good',
    frontFtPricing: 2450,
    unitPrice: 145,
    reproCost: 355_225,
    age: 15,
    ecoLvl: 'Standard',
    pctAssess: 85,
    relParcel: 'PARCEL-0042',
    totValue: 301_952,
    assmtVal: 256_660,
    marketVal: 325_000,
  },
];

export const mockUploadedDocuments: DocumentItem[] = [
  { name: 'Parcel Image', dateUploaded: '2026-11-03', uploadedBy: 'J. Reyes', documentType: 'Parcel Image' },
  { name: 'Transfer of Attorney', dateUploaded: '2026-10-18', uploadedBy: 'M. Cole', documentType: 'Transfer of Attorney' },
  { name: 'Client Documentation', dateUploaded: '2026-09-27', uploadedBy: 'J. Reyes', documentType: 'Client Documentation' },
  { name: 'Correspondence', dateUploaded: '2026-08-12', uploadedBy: 'A. Patel', documentType: 'Correspondence' },
  { name: 'Misc Document', dateUploaded: '2026-07-05', uploadedBy: 'M. Cole', documentType: 'Misc Document' },
];

export const mockTaxpayer: Taxpayer = {
  name: 'Jordan A. Reyes',
  entity: 'Reyes Family Holdings',
  contactEmail: 'j.reyes@ridgeviewmail.com',
  mailingAddress: '4821 Cedar Hollow Lane, Ridgeview, 07042',
  notes: 'Owner-occupied; appeal filed 2026-11-03.',
};

export const mockGenerateDocuments: GenerateDocumentItem[] = [
  { name: 'Property Information Sheet', checked: true },
  { name: 'Comparables', checked: false },
  { name: 'Buff Card', checked: false },
  { name: 'Board of Review Form', checked: true },
  { name: 'Legal Brief', checked: false },
  { name: 'PTAB', checked: false },
  { name: 'CCAO Attorney Authorization', checked: false },
  { name: 'Board of Review Attorney Authorization', checked: false },
];

export const mockSpecialIndicators: SpecialIndicators = { status: 'None' };

export const mockUser: PortalUser = { name: 'Jordan A. Reyes' };

export const sidebarGroups: SidebarNavGroup[] = [
  {
    label: 'Properties',
    items: [
      { label: 'Property' },
      { label: 'Taxpayer' },
      { label: 'Appeals' },
      { label: 'Billing' },
    ],
  },
  {
    label: 'Admin',
    items: [
      { label: 'Batch Processing' },
      { label: 'Company/Firm Info' },
      { label: 'Townships' },
      { label: 'Users' },
    ],
  },
];

export const subNavTabs: SubNavTab[] = ['Overview', 'Map', 'Comparables'];

export const documentTypes: DocumentType[] = [
  'Parcel Image',
  'Transfer of Attorney',
  'Client Documentation',
  'Correspondence',
  'Misc Document',
];