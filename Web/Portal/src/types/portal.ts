/**
 * Shared type definitions for the Tax Appeal Portal.
 * Every prop and fixture is explicitly typed — no `any` anywhere.
 */

export interface Property {
  id: string;
  name: string;
  imageUrl: string;
  address: string;
  township: string;
  propertyClass: string;
  taxCode: string;
  buildingSqFt: number;
  landSqFt: number;
}

export interface PropertySpecs {
  resType: string;
  buildingUse: string;
  aptDesc: string;
  baths: number;
  basement: string;
  attic: string;
  acType: string;
  fireplace: string;
  garage: string;
}

export interface AssessmentYear {
  year: number;
  passType: '2nd Pass' | 'Final';
  land: number;
  imp: number;
  total: number;
}

export interface DetailRow {
  rowType: 'Land' | 'Improvement';
  recNumber: string;
  unitClass: string;
  condUnit: string;
  frontFtPricing: number;
  unitPrice: number;
  reproCost: number;
  age: number;
  ecoLvl: string;
  pctAssess: number;
  relParcel: string;
  totValue: number;
  assmtVal: number;
  marketVal: number;
}

export type DocumentType =
  | 'Parcel Image'
  | 'Transfer of Attorney'
  | 'Client Documentation'
  | 'Correspondence'
  | 'Misc Document';

export interface DocumentItem {
  name: string;
  dateUploaded: string;
  uploadedBy: string;
  documentType: DocumentType;
}

export interface Taxpayer {
  name: string;
  entity: string;
  contactEmail: string;
  mailingAddress: string;
  notes: string;
}

export interface GenerateDocumentItem {
  name: string;
  checked: boolean;
}

export interface SpecialIndicators {
  status: 'None';
}

export interface PortalUser {
  name: string;
}

export interface SidebarNavItem {
  label: string;
}

export interface SidebarNavGroup {
  label: string;
  items: SidebarNavItem[];
}

export type SubNavTab = 'Overview' | 'Map' | 'Comparables';

export interface OverviewProps {
  property: Property;
  propertySpecs: PropertySpecs;
  assessmentYears: AssessmentYear[];
  detailRows: DetailRow[];
  uploadedDocuments: DocumentItem[];
  taxpayer: Taxpayer;
  generateDocuments: GenerateDocumentItem[];
  specialIndicators: SpecialIndicators;
  subNavTabs: SubNavTab[];
}