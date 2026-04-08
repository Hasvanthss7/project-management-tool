type StatsCardProps = {
  title: string;
  value: number;
};

const StatsCard = ({ title, value }: StatsCardProps) => {
  return (
    <div className="bg-white p-6 rounded-lg shadow hover:shadow-lg transition">
      <h3 className="text-gray-500">{title}</h3>
      <p className="text-2xl font-bold mt-2">{value}</p>
    </div>
  );
};

export default StatsCard;