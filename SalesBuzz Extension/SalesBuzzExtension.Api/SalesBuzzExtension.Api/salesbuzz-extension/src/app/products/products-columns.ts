import { ControlTypes, DataTypes, IColumns } from 'salesbuzz-public-sdk';

export const ProductsColumns: IColumns[] = [
  {
    DomID: 'ItemNo',
    Name: 'ItemNo',
    DisplayName: 'Item No',
    DataType: DataTypes.Text,
    controlType: ControlTypes.Text,
    IsEditable: true,
    IsFilterable: true,
    IsVisible: true,
    Width: 140,
  },

  {
    DomID: 'ItemNameE',
    Name: 'ItemNameE',
    DisplayName: 'Name (EN)',
    DataType: DataTypes.Text,
    controlType: ControlTypes.Text,
    IsEditable: true,
    IsFilterable: true,
    IsVisible: true,
    Width: 220,
  },

  {
    DomID: 'ItemNameA',
    Name: 'ItemNameA',
    DisplayName: 'Name (AR)',
    DataType: DataTypes.Text,
    controlType: ControlTypes.Text,
    IsEditable: true,
    IsFilterable: true,
    IsVisible: true,
    Width: 220,
  },

  {
    DomID: 'DefaultUOM',
    Name: 'DefaultUOM',
    DisplayName: 'UOM',
    DataType: DataTypes.Text,
    controlType: ControlTypes.Text,
    IsEditable: true,
    IsFilterable: true,
    IsVisible: true,
    Width: 100,
  },

  {
    DomID: 'BrandNo',
    Name: 'BrandNo',
    DisplayName: 'Brand',
    DataType: DataTypes.Text,
    controlType: ControlTypes.Text,
    IsEditable: true,
    IsFilterable: true,
    IsVisible: true,
    Width: 100,
  },

  {
    DomID: 'CategoryID',
    Name: 'CategoryID',
    DisplayName: 'Category',
    DataType: DataTypes.Text,
    controlType: ControlTypes.Text,
    IsEditable: true,
    IsFilterable: true,
    IsVisible: true,
    Width: 120,
  },

  {
    DomID: 'Buid',
    Name: 'Buid',
    DisplayName: 'BU',
    DataType: DataTypes.Text,
    controlType: ControlTypes.Text,
    IsEditable: false,
    IsFilterable: true,
    IsVisible: true,
    Width: 90,
  },

  {
    DomID: 'EnableReturn',
    Name: 'EnableReturn',
    DisplayName: 'Return',
    DataType: DataTypes.Boolean,
    controlType: ControlTypes.CheckBox,
    IsEditable: true,
    IsFilterable: true,
    IsVisible: true,
    Width: 90,
  },
];
